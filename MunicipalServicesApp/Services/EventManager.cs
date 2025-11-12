using System;
using System.Collections.Generic;
using System.Linq;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Services
{
    public class EventManager
    {
        // Primary hash table for quick lookup by id
        private Dictionary<Guid, EventItem> _eventsById = new Dictionary<Guid, EventItem>();

        // SortedDictionary keyed by start date (for date-range queries)
        // One date can have multiple events so we store a list
        private SortedDictionary<DateTime, List<EventItem>> _eventsByDate = new SortedDictionary<DateTime, List<EventItem>>();

        // Set of categories for uniqueness queries
        private HashSet<string> _categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Queue to store recent searches (simple FIFO)
        private Queue<string> _searchQueue = new Queue<string>();

        // Stack to store recently viewed event IDs (LIFO)
        private Stack<Guid> _recentlyViewed = new Stack<Guid>();

        // Priority queue for featured events
        private PriorityQueue<EventItem> _featured = new PriorityQueue<EventItem>(ascending: false);

        // Search frequency dictionary (term -> count)
        private Dictionary<string, int> _searchFrequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Max search history retained
        private const int MaxSearchHistory = 50;

        public EventManager()
        {
            SeedSampleEvents();
        }

        // Add a single event
        public void AddEvent(EventItem ev)
        {
            _eventsById[ev.Id] = ev;

            var keyDate = ev.StartDate.Date;
            if (!_eventsByDate.ContainsKey(keyDate))
                _eventsByDate[keyDate] = new List<EventItem>();
            _eventsByDate[keyDate].Add(ev);

            _categories.Add(ev.Category ?? "Uncategorized");

            // add to featured PQ if priority > 0
            if (ev.Priority > 0)
                _featured.Enqueue(ev, ev.Priority);
        }

        // Get upcoming events (all events from today forward)
        public List<EventItem> GetUpcomingEvents()
        {
            var today = DateTime.Today;
            var result = new List<EventItem>();
            foreach (var kvp in _eventsByDate)
            {
                if (kvp.Key >= today)
                    result.AddRange(kvp.Value);
            }

            // sort by StartDate then priority
            return result.OrderBy(e => e.StartDate).ThenByDescending(e => e.Priority).ToList();
        }

        // Search by category, optional start/end date, optional keyword
        public List<EventItem> Search(string category = null, DateTime? start = null, DateTime? end = null, string keyword = null)
        {
            // normalize inputs
            if (!string.IsNullOrWhiteSpace(category))
                category = category.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
                keyword = keyword.Trim();

            // record search (simple)
            if (!string.IsNullOrWhiteSpace(keyword))
                RecordSearch(keyword);
            else if (!string.IsNullOrWhiteSpace(category))
                RecordSearch(category);

            var results = new List<EventItem>();

            DateTime from = start?.Date ?? DateTime.MinValue;
            DateTime to = end?.Date ?? DateTime.MaxValue;

            // Use sorted dictionary to iterate only relevant date keys
            foreach (var kvp in _eventsByDate)
            {
                if (kvp.Key < from || kvp.Key > to) continue;
                foreach (var ev in kvp.Value)
                {
                    if (!string.IsNullOrWhiteSpace(category) && !string.Equals(ev.Category, category, StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        // match title, description or tags
                        if (!(ev.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                          || ev.Description.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                          || ev.Tags.Any(t => t.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)))
                        {
                            continue;
                        }
                    }
                    results.Add(ev);
                }
            }

            // Sort results by date then priority
            return results.OrderBy(e => e.StartDate).ThenByDescending(e => e.Priority).ToList();
        }

        // Returns a set of unique categories
        public HashSet<string> GetCategories()
        {
            return new HashSet<string>(_categories, StringComparer.OrdinalIgnoreCase);
        }

        // Mark event as viewed (push to stack)
        public void MarkViewed(Guid id)
        {
            if (_eventsById.ContainsKey(id))
            {
                _recentlyViewed.Push(id);
                // keep stack reasonably sized
                while (_recentlyViewed.Count > 100)
                    _recentlyViewed.Pop();
            }
        }

        // Get recently viewed event items
        public List<EventItem> GetRecentlyViewed(int n = 5)
        {
            var ids = _recentlyViewed.Take(n).ToList();
            return ids.Where(id => _eventsById.ContainsKey(id)).Select(id => _eventsById[id]).ToList();
        }

        // Get featured events from priority queue (peek top N)
        public List<EventItem> GetFeatured(int n = 5)
        {
            var outList = new List<EventItem>();
            // We don't want to dequeue permanently; copy PQ items. Easiest approach: iterate underlying structure not exposed.
            // Since our PQ is simple, we re-run a priority pick using events list.
            var all = _eventsById.Values.Where(ev => ev.Priority > 0).OrderByDescending(ev => ev.Priority).ThenBy(ev => ev.StartDate).Take(n);
            outList.AddRange(all);
            return outList;
        }

        // Recommendation engine: based on recent searches and categories frequency
        public List<EventItem> Recommend(int max = 5)
        {
            var recommendations = new List<EventItem>();

            // If there are search terms, rank categories by frequency of search matches
            var topSearches = _searchFrequency.OrderByDescending(kv => kv.Value).Take(5).Select(kv => kv.Key).ToList();
            var recommendedSet = new HashSet<Guid>();

            // 1) Match by topSearch keywords in title/description/tags
            foreach (var term in topSearches)
            {
                var matches = _eventsById.Values.Where(ev =>
                    ev.Title.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    ev.Description.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    ev.Tags.Any(t => t.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                    .OrderBy(ev => ev.StartDate);

                foreach (var m in matches)
                {
                    if (recommendedSet.Add(m.Id))
                        recommendations.Add(m);
                    if (recommendations.Count >= max) return recommendations;
                }
            }

            // 2) If still low, recommend by user's most-searched categories (fallback)
            var categoryCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in _searchFrequency)
            {
                // if a search term matches a known category, bump it
                if (_categories.Contains(kv.Key))
                    categoryCounts[kv.Key] = kv.Value;
            }
            var topCats = categoryCounts.OrderByDescending(k => k.Value).Select(k => k.Key).Take(3);
            foreach (var cat in topCats)
            {
                var matches = _eventsById.Values.Where(ev => string.Equals(ev.Category, cat, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(ev => ev.StartDate);
                foreach (var m in matches)
                {
                    if (recommendedSet.Add(m.Id))
                        recommendations.Add(m);
                    if (recommendations.Count >= max) return recommendations;
                }
            }

            // 3) Final fallback: soonest upcoming events not already recommended
            var upcoming = GetUpcomingEvents().Where(ev => !recommendedSet.Contains(ev.Id));
            foreach (var u in upcoming)
            {
                if (recommendedSet.Add(u.Id))
                    recommendations.Add(u);
                if (recommendations.Count >= max) return recommendations;
            }

            return recommendations;
        }

        // Records a search term into queue & frequency dictionary
        private void RecordSearch(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return;
            _searchQueue.Enqueue(term);
            if (_searchQueue.Count > MaxSearchHistory)
                _searchQueue.Dequeue();

            if (!_searchFrequency.ContainsKey(term))
                _searchFrequency[term] = 0;
            _searchFrequency[term]++;

            // Keep dictionary bounded optionally (not necessary here)
            if (_searchFrequency.Count > 500)
            {
                // prune low frequency terms (simple)
                var toRemove = _searchFrequency.Where(kv => kv.Value <= 1).Select(kv => kv.Key).Take(50).ToList();
                foreach (var r in toRemove) _searchFrequency.Remove(r);
            }
        }

        // Create some sample events to work with
        private void SeedSampleEvents()
        {
            // Clear existing
            _eventsById.Clear();
            _eventsByDate.Clear();
            _categories.Clear();

            var list = new List<EventItem>
            {
                new EventItem {
                    Title = "Community Clean-up",
                    Category = "Community",
                    StartDate = DateTime.Today.AddDays(3),
                    EndDate = DateTime.Today.AddDays(3).AddHours(3),
                    Location = "Central Park",
                    Description = "Join volunteers to clean the park and surrounding streets.",
                    Priority = 3,
                    Tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase){"cleanup","volunteer","environment"}
                },
                new EventItem {
                    Title = "Local Job Fair",
                    Category = "Employment",
                    StartDate = DateTime.Today.AddDays(7),
                    EndDate = DateTime.Today.AddDays(7).AddHours(5),
                    Location = "Town Hall",
                    Description = "Meet employers and apply for entry-level positions.",
                    Priority = 5,
                    Tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase){"jobs","careers","employers"}
                },
                new EventItem {
                    Title = "Road Safety Workshop",
                    Category = "Safety",
                    StartDate = DateTime.Today.AddDays(2),
                    EndDate = DateTime.Today.AddDays(2).AddHours(2),
                    Location = "Community Center",
                    Description = "Learn road safety for pedestrians and drivers.",
                    Priority = 2,
                    Tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase){"safety","roads","workshop"}
                },
                new EventItem {
                    Title = "Garden Produce Market",
                    Category = "Market",
                    StartDate = DateTime.Today.AddDays(1),
                    EndDate = DateTime.Today.AddDays(1).AddHours(4),
                    Location = "Market Square",
                    Description = "Local producers sell fresh vegetables and crafts.",
                    Priority = 1,
                    Tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase){"market","food","produce"}
                },
                new EventItem {
                    Title = "Health Screening Day",
                    Category = "Health",
                    StartDate = DateTime.Today.AddDays(5),
                    EndDate = DateTime.Today.AddDays(5).AddHours(6),
                    Location = "Clinic",
                    Description = "Free blood pressure, diabetes, and BMI checks.",
                    Priority = 4,
                    Tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase){"health","clinic","screening"}
                }
            };

            foreach (var ev in list)
                AddEvent(ev);
        }
    }
}

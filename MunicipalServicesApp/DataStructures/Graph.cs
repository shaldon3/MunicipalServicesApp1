using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesApp
{
    public class Graph<T>
    {
        // Adjacency list representation
        private Dictionary<T, List<(T Destination, double Weight)>> adjacencyList;

        // Public read-only access to all nodes
        public IEnumerable<T> Nodes => adjacencyList.Keys;

        public Graph()
        {
            adjacencyList = new Dictionary<T, List<(T, double)>>();
        }

        // === NODE METHODS ===

        // Add a vertex to the graph
        public void AddVertex(T vertex)
        {
            if (!adjacencyList.ContainsKey(vertex))
            {
                adjacencyList[vertex] = new List<(T, double)>();
            }
        }

        // Alias for AddVertex() — used by your form
        public void AddNode(T node)
        {
            AddVertex(node);
        }

        // === EDGE METHODS ===

        // Add an edge between two nodes with a given weight
        public void AddEdge(T from, T to, double weight)
        {
            AddVertex(from);
            AddVertex(to);
            adjacencyList[from].Add((to, weight));
            adjacencyList[to].Add((from, weight)); // undirected graph
        }

        // === TRAVERSAL METHODS ===

        // Breadth-First Search (BFS)
        public List<T> BFS(T start)
        {
            var visited = new HashSet<T>();
            var queue = new Queue<T>();
            var result = new List<T>();

            if (!adjacencyList.ContainsKey(start))
                return result;

            visited.Add(start);
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var vertex = queue.Dequeue();
                result.Add(vertex);

                foreach (var (neighbor, _) in adjacencyList[vertex])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return result;
        }

        // Depth-First Search (DFS)
        public List<T> DFS(T start)
        {
            var visited = new HashSet<T>();
            var result = new List<T>();
            DFSHelper(start, visited, result);
            return result;
        }

        private void DFSHelper(T vertex, HashSet<T> visited, List<T> result)
        {
            if (!adjacencyList.ContainsKey(vertex) || visited.Contains(vertex))
                return;

            visited.Add(vertex);
            result.Add(vertex);

            foreach (var (neighbor, _) in adjacencyList[vertex])
            {
                DFSHelper(neighbor, visited, result);
            }
        }

        // === MINIMUM SPANNING TREE ===

        // Original MST method (Prim’s algorithm)
        public List<(T From, T To, double Weight)> GetMinimumSpanningTree()
        {
            var mstEdges = new List<(T, T, double)>();
            var visited = new HashSet<T>();
            var priorityQueue = new List<(T From, T To, double Weight)>();

            if (adjacencyList.Count == 0)
                return mstEdges;

            T start = adjacencyList.Keys.First();
            visited.Add(start);

            // Add all edges from start node
            foreach (var (neighbor, weight) in adjacencyList[start])
                priorityQueue.Add((start, neighbor, weight));

            while (priorityQueue.Count > 0)
            {
                // Get smallest weight edge
                var edge = priorityQueue.OrderBy(e => e.Weight).First();
                priorityQueue.Remove(edge);

                if (visited.Contains(edge.To))
                    continue;

                visited.Add(edge.To);
                mstEdges.Add(edge);

                foreach (var (neighbor, weight) in adjacencyList[edge.To])
                {
                    if (!visited.Contains(neighbor))
                    {
                        priorityQueue.Add((edge.To, neighbor, weight));
                    }
                }
            }

            return mstEdges;
        }

        // Alias method for compatibility with your code
        public List<(T From, T To, double Weight)> PrimMST()
        {
            return GetMinimumSpanningTree();
        }

        // === DISPLAY METHODS ===

        public void DisplayGraph()
        {
            foreach (var node in adjacencyList)
            {
                Console.Write($"{node.Key}: ");
                foreach (var (neighbor, weight) in node.Value)
                {
                    Console.Write($" -> {neighbor} ({weight})");
                }
                Console.WriteLine();
            }
        }

        public void DisplayMST()
        {
            var mst = GetMinimumSpanningTree();
            Console.WriteLine("\nMinimum Spanning Tree:");
            foreach (var (from, to, weight) in mst)
            {
                Console.WriteLine($"{from} -- {weight} --> {to}");
            }
        }
    }
}

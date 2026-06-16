#nullable disable
using System;

namespace UberSimulator
{
    class Graph
    {
        public VertexNode Head;
        private Random random = new Random();

        public VertexNode GetVertex(int id)
        {
            VertexNode current = Head;
            while (current != null)
            {
                if (current.Id == id) return current;
                current = current.Next;
            }
            return null;
        }

        public void AddVertex(int id)
        {
            if (GetVertex(id) != null) return;
            VertexNode newNode = new VertexNode(id);
            newNode.Next = Head;
            Head = newNode;
        }

        public bool AddEdge(int v1, int v2, double distance, double time)
        {
            AddVertex(v1);
            AddVertex(v2);

            VertexNode node1 = GetVertex(v1);
            VertexNode node2 = GetVertex(v2);

            // Validar si ya existe la arista
            EdgeNode currentEdge = node1.EdgesHead;
            while (currentEdge != null)
            {
                if (currentEdge.DestVertex == v2) return false;
                currentEdge = currentEdge.Next;
            }

            // Grafo no dirigido: agregar en ambas direcciones
            EdgeNode edge1 = new EdgeNode(v2, distance, time);
            edge1.Next = node1.EdgesHead;
            node1.EdgesHead = edge1;

            EdgeNode edge2 = new EdgeNode(v1, distance, time);
            edge2.Next = node2.EdgesHead;
            node2.EdgesHead = edge2;

            return true;
        }

        public int GetRandomVertex()
        {
            if (Head == null) return -1;
            int count = 0;
            VertexNode curr = Head;
            while (curr != null) { count++; curr = curr.Next; }

            int target = random.Next(0, count);
            curr = Head;
            for (int i = 0; i < target; i++) curr = curr.Next;

            return curr.Id;
        }

        public void FindBestPath(int current, int target, int currentDepth, int maxDepth, double currentDist, double currentTime, CustomIntList visited, ref double bestDist, ref double bestTime, ref bool found)
        {
            if (currentDepth > maxDepth) return;
            if (current == target)
            {
                found = true;
                if (currentDist < bestDist)
                {
                    bestDist = currentDist;
                    bestTime = currentTime;
                }
                return;
            }

            visited.Add(current);
            VertexNode node = GetVertex(current);
            if (node != null)
            {
                EdgeNode edge = node.EdgesHead;
                while (edge != null)
                {
                    if (!visited.Contains(edge.DestVertex))
                    {
                        FindBestPath(edge.DestVertex, target, currentDepth + 1, maxDepth, currentDist + edge.Distance, currentTime + edge.Time, visited, ref bestDist, ref bestTime, ref found);
                    }
                    edge = edge.Next;
                }
            }
            visited.Remove(current); // Backtracking
        }

        public void FindReachable(int current, int currentDepth, int maxDepth, double currentTime, ReachableList results)
        {
            results.AddOrUpdate(current, currentTime);
            if (currentDepth >= maxDepth) return;

            VertexNode node = GetVertex(current);
            if (node != null)
            {
                EdgeNode edge = node.EdgesHead;
                while (edge != null)
                {
                    FindReachable(edge.DestVertex, currentDepth + 1, maxDepth, currentTime + edge.Time, results);
                    edge = edge.Next;
                }
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace DoubleList
{
    public class DoubleLinkedList<T>
    {
        private DoubleNode<T>? _head;
        private DoubleNode<T>? _tail;

        public DoubleLinkedList()
        {
            _head = null;
            _tail = null;
        }

        // ============================
        // INSERT IN ASCENDING ORDER
        // ============================
        public void InsertInOrder(T data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (!(data is IComparable<T>))
                throw new InvalidOperationException("El tipo de dato debe implementar IComparable<T>.");

            var newNode = new DoubleNode<T>(data);

            // Empty list
            if (_head == null)
            {
                _head = _tail = newNode;
                return;
            }

            var current = _head;
            while (current != null && ((IComparable<T>)current.Data!).CompareTo(data) < 0)
            {
                current = current.Next;
            }

            // Insert at the end
            if (current == null)
            {
                _tail!.Next = newNode;
                newNode.Prev = _tail;
                _tail = newNode;
            }
            // Insert at the beginning
            else if (current == _head)
            {
                newNode.Next = _head;
                _head.Prev = newNode;
                _head = newNode;
            }
            // Insert in the middle
            else
            {
                newNode.Next = current;
                newNode.Prev = current.Prev;
                current.Prev!.Next = newNode;
                current.Prev = newNode;
            }
        }

        // ============================
        // DISPLAY FORWARD AND BACKWARD
        // ============================
        public string GetForward()
        {
            if (_head == null) return "La lista está vacía.";

            var output = string.Empty;
            var current = _head;
            while (current != null)
            {
                output += $"{current.Data} <=> ";
                current = current.Next;
            }
            return output.Substring(0, output.Length - 5);
        }

        public string GetBackward()
        {
            if (_tail == null) return "La lista está vacía.";

            var output = string.Empty;
            var current = _tail;
            while (current != null)
            {
                output += $"{current.Data} <=> ";
                current = current.Prev;
            }
            return output.Substring(0, output.Length - 5);
        }

        // ============================
        // SORT DESCENDING (REVERSE)
        // ============================
        public void SortDescending()
        {
            if (_head == null || _head.Next == null)
                return;

            var current = _head;
            DoubleNode<T>? temp = null;

            // Swap next and prev for each node
            while (current != null)
            {
                temp = current.Prev;
                current.Prev = current.Next;
                current.Next = temp;
                current = current.Prev;
            }

            // Swap head and tail
            if (temp != null)
            {
                _tail = _head;
                _head = temp.Prev;
            }

            Console.WriteLine("Lista ordenada descendentemente.");
        }

        // ============================
        // EXISTS
        // ============================
        public bool Exists(T value)
        {
            var current = _head;
            while (current != null)
            {
                if (current.Data != null && current.Data.Equals(value))
                    return true;
                current = current.Next;
            }
            return false;
        }

        // ============================
        // REMOVE ONE OCCURRENCE
        // ============================
        public void RemoveOne(T value)
        {
            if (_head == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            var current = _head;
            while (current != null)
            {
                if (current.Data != null && current.Data.Equals(value))
                {
                    if (current == _head)
                    {
                        _head = _head.Next;
                        if (_head != null) _head.Prev = null;
                        else _tail = null;
                    }
                    else if (current == _tail)
                    {
                        _tail = _tail.Prev;
                        if (_tail != null) _tail.Next = null;
                        else _head = null;
                    }
                    else
                    {
                        current.Prev!.Next = current.Next;
                        current.Next!.Prev = current.Prev;
                    }

                    Console.WriteLine($"Se eliminó una ocurrencia de: {value}");
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine($"No se encontró el elemento: {value}");
        }

        // ============================
        // REMOVE ALL OCCURRENCES
        // ============================
        public void RemoveAll(T value)
        {
            if (_head == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            bool found = false;
            var current = _head;

            while (current != null)
            {
                var next = current.Next;
                if (current.Data != null && current.Data.Equals(value))
                {
                    found = true;
                    if (current == _head)
                    {
                        _head = _head.Next;
                        if (_head != null) _head.Prev = null;
                        else _tail = null;
                    }
                    else if (current == _tail)
                    {
                        _tail = _tail.Prev;
                        if (_tail != null) _tail.Next = null;
                        else _head = null;
                    }
                    else
                    {
                        current.Prev!.Next = current.Next;
                        current.Next!.Prev = current.Prev;
                    }
                }
                current = next;
            }

            if (found)
                Console.WriteLine($"Se eliminaron todas las ocurrencias de: {value}");
            else
                Console.WriteLine($"No se encontró el elemento: {value}");
        }

        // ============================
        // MODES
        // ============================
        public void ShowModes()
        {
            if (_head == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            var count = new Dictionary<T, int>();
            var current = _head;

            while (current != null)
            {
                if (current.Data != null)
                {
                    if (!count.ContainsKey(current.Data))
                        count[current.Data] = 1;
                    else
                        count[current.Data]++;
                }
                current = current.Next;
            }

            int max = count.Values.Max();
            var modes = count.Where(x => x.Value == max).Select(x => x.Key).ToList();

            if (max == 1)
                Console.WriteLine("No hay moda, todos los elementos son únicos.");
            else if (modes.Count == 1)
                Console.WriteLine($"La moda es: {modes.First()} (ocurrencias: {max})");
            else
                Console.WriteLine($"Las modas son: {string.Join(", ", modes)} (ocurrencias: {max})");
        }

        // ============================
        // GRAPH
        // ============================
        public void ShowGraph()
        {
            if (_head == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            var count = new Dictionary<T, int>();
            var current = _head;

            while (current != null)
            {
                if (current.Data != null)
                {
                    if (!count.ContainsKey(current.Data))
                        count[current.Data] = 1;
                    else
                        count[current.Data]++;
                }
                current = current.Next;
            }

            Console.WriteLine("\nGráfico de ocurrencias:");
            foreach (var item in count)
            {
                Console.WriteLine($"{item.Key} {new string('*', item.Value)}");
            }
        }
    }
}
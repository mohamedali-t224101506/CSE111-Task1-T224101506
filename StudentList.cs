// Name: Mohamed Ali Ramadan
// Student ID: T224101506

using System;

namespace Cse111Task1
{
    // Singly linked list of students. No arrays and no List<T>.
    public class StudentList
    {
        public Student? First;
        public Student? Last;
        public int Count;

        // O(1)
        public void AddFront(int id)
        {
            Student node = new Student(id);
            node.Next = First;
            First = node;
            if (Last == null) Last = node;
            Count++;
        }

        // O(1), uses Last
        public void AddEnd(int id)
        {
            Student node = new Student(id);
            if (Last == null)
            {
                First = node;
                Last = node;
            }
            else
            {
                Last.Next = node;
                Last = node;
            }
            Count++;
        }

        // O(n): drops the first match
        public bool Remove(int id)
        {
            Student? prev = null;
            Student? cur = First;
            while (cur != null && cur.Id != id)
            {
                prev = cur;
                cur = cur.Next;
            }
            if (cur == null) return false; // empty or missing

            if (prev == null) First = cur.Next; // removing the first
            else prev.Next = cur.Next;

            if (cur == Last) Last = prev; // removing the last (prev is null if it was the only one)

            cur.Next = null;
            Count--;
            return true;
        }

        // O(n): turns the line around in place
        public void Reverse()
        {
            Student? prev = null;
            Student? cur = First;
            Last = First;
            while (cur != null)
            {
                Student? next = cur.Next; // save Next before overwriting
                cur.Next = prev;
                prev = cur;
                cur = next;
            }
            First = prev;
        }

        // O(n): ids from first to last, separated by spaces
        public void Print()
        {
            Student? cur = First;
            while (cur != null)
            {
                Console.Write(cur.Id);
                if (cur.Next != null) Console.Write(" ");
                cur = cur.Next;
            }
            Console.WriteLine();
        }
    }
}

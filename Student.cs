namespace Cse111Task1
{
    // One node of the class list.
    public class Student
    {
        public int Id;
        public Student? Next;

        public Student(int id)
        {
            Id = id;
            Next = null;
        }
    }
}

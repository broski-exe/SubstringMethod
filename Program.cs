namespace Substring_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Substringer\n-----------");



            string s = "FCSDACVSDBDVSACBCDBABCDDVABFCD";
            string sub1 = "AB";
            string sub2 = "CD";
            

            while(s.Contains(sub1))
            {
                int index = s.IndexOf(sub1);
                s = s.Remove(index, sub1.Length);
                while (s.Contains(sub2))
                {
                    index = s.IndexOf(sub2);
                    s = s.Remove(index, sub2.Length);   
                }   
            }
            Console.WriteLine($"\nYour string {s} has a length of {s.Length}");

        }
    }
}

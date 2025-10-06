namespace Assigment_02
{
    internal class Program
    {
        static void Main()
        {

            #region Question 1
            /*
             * Q 1
             Define a struct "Person" with properties "Name" and "Age". Create
             an array of three "Person" objects and populate it with data. Then,
             write a C# program to display the details of all the persons in the
             array.
             */

            /*
            Person[] Members = new Person[3];

            // Populate data
            Members[0].Name = "Ali";
            Members[0].Age = 22;

            Members[1].Name = "Sara";
            Members[1].Age = 19;

            Members[2].Name = "Omar";
            Members[2].Age = 25;

            
            Console.WriteLine("Details of Persons:");

            foreach (Person p in Members)
            {
                p.Displaydata();
            }

            
            */
            #endregion

            #region Question 2
            /*
             * Q 2
            Create a struct called "Point" to represent a 2D point with properties
            "X" and "Y". Write a C# program that takes two points as input from
            the user and calculates the distance between them.
             */
            /*
            Point p1 = new Point();

            Console.Write("Enter X for first point: ");
            p1.X = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Y for first point: ");
            p1.Y = Convert.ToDouble(Console.ReadLine());

            
            Point p2 = new Point();

            Console.Write("Enter X for second point: ");
            p2.X = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Y for second point: ");
            p2.Y = Convert.ToDouble(Console.ReadLine());

           
            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            Console.WriteLine($"\nDistance between points = {distance:F2}");//F2 --> To display only 2 Numbers after .
            */
            #endregion

            #region Question 3
            /*
             * Q 3
             Create a struct called "Person" with properties "Name" and "Age".
             Write a C# program that takes details of 3 persons as input from the
             user and displays the name and age of the oldest person.
             */

            /*
            Person[] members = new Person[3];

            
            for (int i = 0; i < members.Length; i++)//Take data
            {
                Console.WriteLine($"\nEnter details for person {i + 1}:");
                Console.Write("Name: ");
                members[i].Name = Console.ReadLine();

                Console.Write("Age: ");
                int TAge;
                if (int.TryParse(Console.ReadLine(), out TAge))
                {
                    members[i].Age = TAge;
                }
                else
                {
                    Console.WriteLine("Invalid input");
                    members[i].Age = 0;
                }
            }


            Person oldest = members[0];
            for (int i = 1; i < members.Length; i++)//Find Oldest Person
            {
                if (members[i].Age > oldest.Age)
                {
                    oldest = members[i];
                }
            }

            Console.WriteLine($"\nThe oldest person is: {oldest.Name}, Age: {oldest.Age}");
            */
            #endregion

            #region Question 4
            /*
            Rectangle rectangle = new Rectangle();

            rectangle.Width = 10;
            rectangle.Height = 5;

            rectangle.Width = -3;  //error

           
            rectangle.DisplayInfo();

            */
            #endregion
        }
    }
}

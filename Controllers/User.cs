
namespace UETHackHub.Models
{
    public class User
    {
        // Private fields
        private string fullName;
        private string email;
        private string rollNumber;

        // Constructor
        public User(string fullName, string email, string rollNumber)
        {
            this.fullName = fullName;
            this.email = email;
            this.rollNumber = rollNumber;
        }

        // Properties
        public string FullName
        {
            get { return fullName; }
        }

        public string Email
        {
            get { return email; }
        }

        public string RollNumber
        {
            get { return rollNumber; }
        }

        // Method
        public void DisplayInformation()
        {
            Console.WriteLine("Name: " + fullName);
            Console.WriteLine("Email: " + email);
            Console.WriteLine("Roll Number: " + rollNumber);
        }
    }
}

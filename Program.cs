namespace Assignment3._3
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            StuData.Students.Add(new Student()
            {
                StudentID = 1,
                FirstName = "Tom",
                LastName = "Petty",
                Address = "1361 Lopaka Pl.",
                GPA = 4.00D,
                Monthofadmission = Monthofadmission.October
            });

            Application.Run(new Records());
        }
    }
}
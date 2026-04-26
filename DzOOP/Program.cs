namespace DzOOP
{
    internal class Program
    {
        static void Main()
        {
            // 1
            var book = new FeaturesBook("Рецепты", "Я", 2008, 100, "СМИ");
            Console.WriteLine(book.Info);

            // 2.1
            var u = new User("Иванов", "Иван", "Иванович", 20);
            Console.WriteLine(u.Fio());

            // 2.2
            var pc = new PC("ARDOR GAMING", 3.5, 2, 512);
            Console.WriteLine(pc.Info());

            // 2.3
            var lap = new Laptop("Asus", 3.1, 16, 512, 2);
            Console.WriteLine(lap.Info());

            // 2.4
            var ph = new Phone("iPhone", 18, 6, "iOS", 180);
            Console.WriteLine(ph.Info);
        }
    }
}

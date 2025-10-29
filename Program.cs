namespace övning_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
             // 🧮 3.Enkel Generisk Lista
            //Skapa en generisk klass MyList<T> med metoder för att lägga till och visa element.
            // 💡 Tips: Använd en intern List<T> inuti klassen.


            var namnLista = new GeneriskKlass<string>();
            namnLista.AddItem("Alice");
            namnLista.AddItem("Bob");
            namnLista.ShowItems();

            var talLista = new GeneriskKlass<int>();
            talLista.AddItem(10);
            talLista.AddItem(20);
            talLista.ShowItems();

            var stringLista = new GeneriskKlass<string>();
            //hej
        }
    }
}

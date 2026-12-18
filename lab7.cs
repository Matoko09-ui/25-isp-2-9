using System;

struct Book
{
    public string Author, Genre, Title;
    public int Circulation;
}

class Program
{
    static void Main()
    {
        Book[] books = new Book[5];

        books[0] = new Book { Author = "Пушкин", Genre = "Поэзия", Title = "Евгений Онегин", Circulation = 50000 };
        books[1] = new Book { Author = "Достоевский", Genre = "Роман", Title = "Преступление и наказание", Circulation = 8000 };
        books[2] = new Book { Author = "Толстой", Genre = "Роман", Title = "Война и мир", Circulation = 15000 };
        books[3] = new Book { Author = "Чехов", Genre = "Рассказ", Title = "Вишнёвый сад", Circulation = 3000 };
        books[4] = new Book { Author = "Гоголь", Genre = "Повесть", Title = "Тарас Бульба", Circulation = 12000 };

        for (int i = 0; i < books.Length; i++)
            if (books[i].Circulation <= 10000)
                Console.WriteLine($"{books[i].Author} - \"{books[i].Title}\" ({books[i].Genre}), тираж: {books[i].Circulation}");

        Console.ReadKey();
    }
}
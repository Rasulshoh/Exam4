public class Library : ILibrary
{
    List<Book> _books = new List<Book>();
    public void AddBook (Book book)
    {
        if(book == null)
        {
            System.Console.WriteLine("Xoliyay");
        }
        
    }

    public void DisplayBooks()
    {
        foreach (Book book in _books)
        {
            Console.WriteLine(book);
        }
    }

     public void DeleteBook (int id)
    {
         _books.Remove(book);
    }
      
      public void UpdateBook ( string title , string author)
    {
        
    }
     
     public void SearchByTitle (string title)
    {
        
    }

    public void SearchByAuthor (string author)
    {
        
    }
    

      
    
}
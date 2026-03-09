namespace LibraryManagementSystem.Business.Entities
{
    /// <summary>
    /// Represents a book in the library system
    /// Feature: FE-02 (Book searching and browsing) and FE-04 (Library resource management)
    /// </summary>
    public class Book
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public BookStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation property
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public bool IsAvailable()
        {
            return AvailableCopies > 0 && Status == BookStatus.Available;
        }
    }

    public enum BookStatus
    {
        Available,
        OutOfStock,
        Discontinued
    }
}

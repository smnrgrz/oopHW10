using System;
using System.Globalization;
using System.Text;

class Loan
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }

    
    public DateTime DueDate => LoanDate.AddDays(14);
}

class Program
{
    static void Main()
    {
        
        Console.Write("Member name: ");
        string member = (Console.ReadLine() ?? "").Trim();

        Console.Write("Book title: ");
        string title = (Console.ReadLine() ?? "").Trim();

        
        string bookCode;
        while (true)
        {
            Console.Write("Book code (e.g. LIB-2026-0042): ");
            bookCode = (Console.ReadLine() ?? "").Trim();

            if (bookCode.StartsWith("LIB-") && bookCode.Split('-').Length == 3)
                break;

            Console.WriteLine("Invalid code! Format: LIB-YYYY-NNNN");
        }

        
        DateTime loanDate;
        while (true)
        {
            Console.Write("Loan date (dd.MM.yyyy): ");
            string loanDateText = (Console.ReadLine() ?? "").Trim();

            if (DateTime.TryParseExact(loanDateText, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out loanDate))
                break;

            Console.WriteLine("Invalid date format!");
        }

        Loan loan = new Loan
        {
            Member = member,
            Title = title,
            LoanDate = loanDate
        };

        
        DateTime returnDate;
        while (true)
        {
            Console.Write("Return date (dd.MM.yyyy): ");
            string returnDateText = (Console.ReadLine() ?? "").Trim();

            if (DateTime.TryParseExact(returnDateText, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out returnDate))
                break;

            Console.WriteLine("Invalid date format!");
        }

       
        int lateDays = (returnDate - loan.DueDate).Days;
        if (lateDays < 0) lateDays = 0;

        
        decimal lateFee = lateDays > 0 ? lateDays * 5m : 0m;

        
        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine("---------------------------------");
        receipt.AppendLine($"Member      : {loan.Member}");
        receipt.AppendLine($"Book        : {loan.Title}");
        receipt.AppendLine($"Book Code   : {bookCode}");
        receipt.AppendLine($"Loan Date   : {loan.LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Due Date    : {loan.DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"Return Date : {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Late Days   : {lateDays}");
        receipt.AppendLine($"Late Fee    : {lateFee} TL");
        

        Console.WriteLine();
        Console.WriteLine(receipt.ToString());
    }
}
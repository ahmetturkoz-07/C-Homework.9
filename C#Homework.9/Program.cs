
using System;
using System.Text;
using System.Globalization;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }

    public DateTime DueDate
    {
        get { return LoanDate.AddDays(14); }
    }

    public Loan(string title, string member, DateTime loanDate)
    {
        Title = title;
        Member = member;
        LoanDate = loanDate;
    }

    public int CompareTo(Loan other)
    {
        return DueDate.CompareTo(other.DueDate);
    }
}

class Program
{
    static void Main()
    {
        
        Console.Write("Member name: ");
        string member = (Console.ReadLine() ?? "").Trim();

        Console.Write("Book title: ");
        string title = (Console.ReadLine() ?? "").Trim();

        
        Console.Write("Book code: ");
        string code = (Console.ReadLine() ?? "").Trim();

        if (!code.StartsWith("LIB-"))
        {
            Console.WriteLine("Invalid book code!");
            return;
        }

        string[] parts = code.Split('-');

        if (parts.Length != 3 ||
            parts[1].Length != 4 ||
            !int.TryParse(parts[1], out _) ||
            !int.TryParse(parts[2], out _))
        {
            Console.WriteLine("Invalid book code!");
            return;
        }

        
        Console.Write("Loan date (dd.MM.yyyy): ");
        string loanText = (Console.ReadLine() ?? "").Trim();

        if (!DateTime.TryParseExact(
            loanText,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime loanDate))
        {
            Console.WriteLine("Invalid loan date!");
            return;
        }

        
        Loan loan = new Loan(title, member, loanDate);

        
        Console.Write("Return date (dd.MM.yyyy): ");
        string returnText = (Console.ReadLine() ?? "").Trim();

        if (!DateTime.TryParseExact(
            returnText,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime returnDate))
        {
            Console.WriteLine("Invalid return date!");
            return;
        }

        
        int lateDays = (returnDate - loan.DueDate).Days;

        if (lateDays < 0)
        {
            lateDays = 0;
        }

        int lateFee = lateDays * 5;

        
        StringBuilder receipt = new StringBuilder();

        receipt.AppendLine("===== LIBRARY LOAN RECEIPT =====");
        receipt.AppendLine($"Member: {loan.Member}");
        receipt.AppendLine($"Book: {loan.Title}");
        receipt.AppendLine($"Book Code: {code}");
        receipt.AppendLine($"Loan Date: {loan.LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Due Date: {loan.DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"Return Date: {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Late Days: {lateDays}");
        receipt.AppendLine($"Late Fee: {lateFee} TL");
        receipt.AppendLine("================================");

        Console.WriteLine();
        Console.WriteLine(receipt.ToString());

        
        Console.WriteLine("Due date comparison: " +
            loan.CompareTo(loan));
    }
}


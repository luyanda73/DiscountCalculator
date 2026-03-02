using System;

class DiscountCalculator
{
    static void Main()
    {
        Console.Write("Enter total bill amount: ");
        double bill = double.Parse(Console.ReadLine());

        Console.WriteLine("Select Category: 1. Senior Citizen, 2. Regular, 3. Industrial");
        int category = int.Parse(Console.ReadLine());

        double discountRate = 0;

        switch (category)
        {
            case 1: discountRate = 0.20; break; // 20% off
            case 2: discountRate = 0.05; break; // 5% off
            case 3: discountRate = 0.15; break; // 15% off
            default: Console.WriteLine("Invalid Category. No discount applied."); break;
        }

        double discountAmount = bill * discountRate;
        double finalBill = bill - discountAmount;

        Console.WriteLine($"Discount: {discountAmount}");
        Console.WriteLine($"Final Payable Amount: {finalBill}");
    }
}
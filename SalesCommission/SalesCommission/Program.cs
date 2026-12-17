// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";

decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlySalesTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}

else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;

    // ========== REPORT ==========
    Console.WriteLine(new string('=', 50));
    Console.WriteLine($"{new string(' ', 8)}MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine(new string('=', 50));

    Console.WriteLine($"{"Employee Name",-23}: {employeeName}");

    Console.WriteLine(new string('-', 50));

    Console.WriteLine($"{"Net Sales",-23}: {netSales:N2} EGP");
}
else
{
    Console.WriteLine(errorMessage);
}


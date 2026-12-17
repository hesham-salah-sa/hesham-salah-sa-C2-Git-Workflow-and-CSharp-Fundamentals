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

    decimal targetAchievement = (netSales / monthlySalesTarget) * 100m;

    // ========== COMMISSION RATE ==========
    decimal commissionRate = 0m;

    if (targetAchievement < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100m)
    {
        commissionRate = 2m;
    }
    else if (targetAchievement < 150m)
    {
        commissionRate = 5m;
    }
    else if (targetAchievement >= 150m)
    {
        commissionRate = 8m;
    }

    // ========== Original Commission ==========
    decimal originalCommission = netSales * (commissionRate / 100m);

    // ========== RETURN PENALTY ==========
    decimal returnRate = (returnedProducts / grossSales) * 100m;

    decimal commissionDeduction = 0m;

    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 50m / 100m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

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


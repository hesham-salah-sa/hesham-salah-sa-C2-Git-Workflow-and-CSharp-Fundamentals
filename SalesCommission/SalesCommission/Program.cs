// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";

decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlySalesTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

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

    decimal originalCommission = netSales * (commissionRate / 100m);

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

}


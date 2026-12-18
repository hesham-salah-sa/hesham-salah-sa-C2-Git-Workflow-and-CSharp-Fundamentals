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
    decimal returnRate = 0m;

    if (grossSales > 0m)
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }

    decimal commissionDeduction = 0m;

    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 50m / 100m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    // ========== Performance ==========
    decimal performanceBonus = 0m;

    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }

    // ========== Performance status ==========
    string performanceStatus;

    if (targetAchievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    // ========== Final Compensation ==========
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // ========== REPORT ==========
    Console.WriteLine(new string('=', 50));
    Console.WriteLine($"{new string(' ', 9)}MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine(new string('=', 50));

    Console.WriteLine($"{"Employee Name",-23}: {employeeName}");

    Console.WriteLine($"{"Basic Salary",-23}: {basicSalary:N2} EGP");

    Console.WriteLine(new string('-', 50));

    Console.WriteLine($"{"Gross Sales",-23}: {grossSales:N2} EGP");
    Console.WriteLine($"{"Returned Products",-23}: {returnedProducts:N2} EGP");
    Console.WriteLine($"{"Net Sales",-23}: {netSales:N2} EGP");
    Console.WriteLine($"{"Monthly Target",-23}: {monthlySalesTarget:N2} EGP");
    Console.WriteLine($"{"Target Achievement",-23}: {targetAchievement:N2}%");

    Console.WriteLine(new string('-', 50));

    Console.WriteLine($"{"Return Rate",-23}: {returnRate:N2}%");
    Console.WriteLine($"{"Commission Rate",-23}: {commissionRate:N2}%");
    Console.WriteLine($"{"Original Commission",-23}: {originalCommission:N2} EGP");
    Console.WriteLine($"{"Commission Deduction",-23}: {commissionDeduction:N2} EGP");
    Console.WriteLine($"{"Final Commission",-23}: {finalCommission:N2} EGP");
    Console.WriteLine($"{"Performance Bonus",-23}: {performanceBonus:N2} EGP");
    
    Console.WriteLine(new string('-', 50));

    Console.WriteLine($"{"Final Compensation",-23}: {finalCompensation:N2} EGP");
    Console.WriteLine($"{"Performance Status",-23}: {performanceStatus}");

    Console.WriteLine(new string('=', 50));
}
else
{
    Console.WriteLine(errorMessage);
}


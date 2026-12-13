string name = "Ayman Zakaria Saad";
int basicSalary = 8000;

int grossSales = 210000;
int returnedProducts = 6000;
int monthlySalesTarget = 120000;

bool isValid = false;
string errorMessage = "";


if (isValid)
{
    int netSales = grossSales - returnedProducts;

    
    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}
else
{
    isValid = true;
}

    Console.WriteLine($"Error: {errorMessage}");



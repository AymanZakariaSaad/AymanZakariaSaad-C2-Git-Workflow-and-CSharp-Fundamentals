string name = "Ayman Zakaria Saad";
int basicSalary = 6000;

int grossSales = 210000;
int returnedProducts = 6000;
int monthlySalesTarget = 120000;

bool isValid = true;
string errorMessage = "";


if (isValid)
{
    int netSales = grossSales - returnedProducts;

    
    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine($"Error: {errorMessage}");
}

// See https://aka.ms/new-console-template for more information
//testing once more

using ConsoleApp1;

Console.WriteLine("hi please tell me what type of customer you are!!: ( Regular/VIP )");

/*
1) i need products
2 i need the user to list through products
3 i gotta be able to add them to a shopping cart
4 i need to shop
hhh
*/

string TypZakaznika = Console.ReadLine();
do
{
    TypZakaznika = Console.ReadLine();
    switch (TypZakaznika)
    {
        case "Regular":
        {
            RegularCustomer Customer = new RegularCustomer();
            break;
        }
        
        case "VIP":
        {
            VIPCustomer Customer = new VIPCustomer();
            break;
        }
        
        default:
            Console.WriteLine("invalid type");
            TypZakaznika = "wrong";
            break;
    }
    
}while(TypZakaznika == "wrong");

//some products
FoodProduct jablko = new FoodProduct();
FoodProduct banan = new FoodProduct();
ClothingProduct tricko = new ClothingProduct();
ClothingProduct kalhoty = new ClothingProduct();

//adding them to list
List<Product> Products = new List<Product>();
Products.Add(jablko);
Products.Add(kalhoty);
Products.Add(banan);
Products.Add(tricko);

Console.WriteLine("- okay hi welcome to the shop heres all the stuff you can do: -");
Console.WriteLine("1) show me a list of products");
Console.WriteLine("2) give me details of the current product");
Console.WriteLine("3) add a certain amount of the object into the cart");
Console.WriteLine("4) show me my cart");
Console.WriteLine("5) pay for all products");
Console.WriteLine("6) leave (with products in store)");

List<Product> cart = new List<Product>();


string Volba = Console.ReadLine();
int i2 = 0;
do{
switch (Volba)
{
    case "1":
    {
        i2 = 0;
        foreach (Product i in Products)
        {
            Console.WriteLine(Products[i2]);
            i2++;
        }
        break;
    }
    
    case "2":
    {
        VIPCustomer Customer = new VIPCustomer();
        break;
    }
    
    default:
        Console.WriteLine("you need to enter a valid option");
        break;
}
}while(Volba != "6");

//cart.Add(jablko);
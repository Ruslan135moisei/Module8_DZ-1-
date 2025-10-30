using System;
interface IBeverage
{
    string GetDescription();
    double Cost();
}
class Espresso : IBeverage
{
    public string GetDescription() => "Эспрессо";
    public double Cost() => 500;
}
class Tea : IBeverage
{
    public string GetDescription() => "Чай";
    public double Cost() => 200;
}
class Latte : IBeverage
{
    public string GetDescription() => "Латте";
    public double Cost() => 550;
}
class Mocha : IBeverage
{
    public string GetDescription() => "Мокка";
    public double Cost() => 400;
}
abstract class BeverageDecorator : IBeverage
{
    protected IBeverage beverage;
    public BeverageDecorator(IBeverage beverage) => this.beverage = beverage;
    public virtual string GetDescription() => beverage.GetDescription();
    public virtual double Cost() => beverage.Cost();
}
class Milk : BeverageDecorator
{
    public Milk(IBeverage beverage) : base(beverage) { }
    public override string GetDescription() => beverage.GetDescription() + ", молоко";
    public override double Cost() => beverage.Cost() + 100;
}
class Sugar : BeverageDecorator
{
    public Sugar(IBeverage beverage) : base(beverage) { }
    public override string GetDescription() => beverage.GetDescription() + ", сахар";
    public override double Cost() => beverage.Cost() + 50;
}
class WhippedCream : BeverageDecorator
{
    public WhippedCream(IBeverage beverage) : base(beverage) { }
    public override string GetDescription() => beverage.GetDescription() + ", сливки";
    public override double Cost() => beverage.Cost() + 100;
}
class Syrup : BeverageDecorator
{
    public Syrup(IBeverage beverage) : base(beverage) { }
    public override string GetDescription() => beverage.GetDescription() + ", сироп";
    public override double Cost() => beverage.Cost() + 75;
}
class Chocolate : BeverageDecorator
{
    public Chocolate(IBeverage beverage) : base(beverage) { }
    public override string GetDescription() => beverage.GetDescription() + ", шоколад";
    public override double Cost() => beverage.Cost() + 150;
}
class Program
{
    static void Main()
    {
        IBeverage order1 = new Milk(new Sugar(new Espresso()));
        Console.WriteLine($"{order1.GetDescription()} = {order1.Cost()} тг");
        IBeverage order2 = new WhippedCream(new Syrup(new Latte()));
        Console.WriteLine($"{order2.GetDescription()} = {order2.Cost()} тг");
        IBeverage order3 = new Chocolate(new Milk(new Mocha()));
        Console.WriteLine($"{order3.GetDescription()} = {order3.Cost()} тг");
    }
}
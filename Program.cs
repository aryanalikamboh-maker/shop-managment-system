using System;
using System.Collections.Generic;
abstract class shop
{
    private int quantity;
    private int rate;
    public int getquant() { return quantity; }
    public int getrat() { return rate; }
    public shop(int rate)
    {
        quantity = 10;
        this.rate = rate;
        Console.WriteLine("--wellcome to habib cooling center--");
    }
    public abstract void paybill();
}
class compressor : shop
{
    private int qun;
    public compressor(int rate, int qun) : base(rate)
    {
        this.qun = qun;
        Console.WriteLine("--you buy compressor--");
    }

    public override void paybill()
    {
        double t = getquant() - qun;
        Console.WriteLine("your bill " + getrat() * qun
            + "\nyour remaining stock in the shop " + t);
    }
}
class gass : shop
{
    private int qun;
    public gass(int rate, int qun) : base(rate)
    {
        this.qun = qun;
        Console.WriteLine("--you buy gas--");
    }

    public override void paybill()
    {
        double t = getquant() - qun;
        Console.WriteLine("your bill " + getrat() * qun
            + "\nyour remaining stock in the shop " + t);
    }
}
class filter : shop
{
    private int qun;
    public filter(int rate, int qun) : base(rate)
    {
        this.qun = qun;
        Console.WriteLine("--you buy filter--");
    }

    public override void paybill()
    {
        double t = getquant() - qun;
        Console.WriteLine("your bill " + getrat() * qun
            + "\nyour remaining stock in the shop " + t);
    }
}
class copperrod : shop
{
    private int qun;
    public copperrod(int rate, int qun) : base(rate)
    {
        this.qun = qun;
        Console.WriteLine("--you buy copper rod--");
    }

    public override void paybill()
    {
        double t = getquant() - qun;
        Console.WriteLine("your bill " + getrat() * qun
            + "\nyour remaining stock in the shop " + t);
    }
}
class pinwall : shop
{
    private int qun;
    public pinwall(int rate, int qun) : base(rate)
    {
        this.qun = qun;
        Console.WriteLine("--you buy pin wall--");
    }

    public override void paybill()
    {
        double t = getquant() - qun;
        Console.WriteLine("your bill " + getrat() * qun
            + "\nyour remaining stock in the shop " + t);
    }
}
class user
{
    public static compressor getcdata()
    {
        Console.WriteLine("enter the price for 1 piece::");
        int t = int.Parse(Console.ReadLine());
        Console.WriteLine("enter the quantity ::");
        int q = int.Parse(Console.ReadLine());
        compressor s = new compressor(t, q);
        return s;
    }
    public static filter getfdata()
    {
        Console.WriteLine("enter the price for 1 piece::");
        int t = int.Parse(Console.ReadLine());
        Console.WriteLine("enter the quantity ::");
        int q = int.Parse(Console.ReadLine());
        filter s = new filter(t, q);
        return s;
    }
    public static pinwall getpdata()
    {
        Console.WriteLine("enter the price for 1 piece::");
        int t = int.Parse(Console.ReadLine());
        Console.WriteLine("enter the quantity ::");
        int q = int.Parse(Console.ReadLine());
        pinwall s = new pinwall(t, q);
        return s;
    }
    public static copperrod getcpdata()
    {
        Console.WriteLine("enter the price for 1 piece::");
        int t = int.Parse(Console.ReadLine());
        Console.WriteLine("enter the quantity ::");
        int q = int.Parse(Console.ReadLine());
        copperrod s = new copperrod(t, q);
        return s;
    }
    public static gass getgdata()
    {
        Console.WriteLine("enter the price for 1 piece::");
        int t = int.Parse(Console.ReadLine());
        Console.WriteLine("enter the quantity ::");
        int q = int.Parse(Console.ReadLine());
        gass s = new gass(t, q);
        return s;
    }
}
class program
{
    static void Main(string[] args)
    {

        shop s = user.getfdata();
        s.paybill();
    }
}
public class Product
{
    private string _name;
    private int _productId;
    private int _quantity;
    private double _pricePerUnit;

    public Product(string name, int id, int quantity, double price)
    {
        _name = name;
        _productId = id;
        _quantity = quantity;
        _pricePerUnit = price;
    }

    public double GetTotal()
    {
        return _pricePerUnit * _quantity;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetProductId()
    {
        return _productId;
    }
}
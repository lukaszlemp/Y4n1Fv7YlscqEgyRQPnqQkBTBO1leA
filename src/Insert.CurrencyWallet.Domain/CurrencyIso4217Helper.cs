namespace Insert.CurrencyWallet.Domain;

//handle decimals count for non-standard currencies
public static class CurrencyIso4217Helper
{
    private const int DefaultCurrencyDecimals = 2;

    private static readonly Dictionary<string, int> NonStandardCurrencyDecimals = new()
    {
        ["JPY"] = 0,  
        ["KRW"] = 0,  
        ["IDR"] = 0,  
        ["VND"] = 0,  
        ["CLP"] = 0,  
        ["TND"] = 0,  
        ["XOF"] = 0,  
        ["XAF"] = 0,  

        ["BHD"] = 3,  
        ["IQD"] = 3,  
        ["KWD"] = 3,  
        ["OMR"] = 3,  
        ["LYD"] = 3,  
        ["JOD"] = 3   
    };

    public static int GetCurrencyDecimals(string currencyCode) 
        => NonStandardCurrencyDecimals.GetValueOrDefault(currencyCode, DefaultCurrencyDecimals);
}
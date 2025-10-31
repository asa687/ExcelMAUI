using System;
using System.Collections.Generic; 
using System.Globalization;

public class BalanceBroughtForward {
    private int year;
    public int month;
    private Dictionary<int, int> accountCodesIncExp = new Dictionary<int, int>(); 
    string[] names = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedMonthNames;

    public BalanceBroughtForward() {

    }

    public BalanceBroughtForward(int year, int month) {
        this.month = month;
        this.year = year;

    }

    public string monthToString() {
        string monthName = names[month - 1];
        return monthName;
    }

    public void addAccount(int account, int cost)
    {
        if (!accountCodesIncExp.ContainsKey(account))
        {
            accountCodesIncExp.Add(account, cost);
        }
    }  
    
    public void addAccounts(int[] account, int[] cost) {
        for (int i = 0; i < account.Length; i++)
        {
            if (!accountCodesIncExp.ContainsKey(account[i])) {
                accountCodesIncExp.Add(account[i], cost[i]);
            }
        }

    } 



}
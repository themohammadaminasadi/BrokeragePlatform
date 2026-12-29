using BrokeragePlatform.Domain.Enums.Symbol;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;
using BrokeragePlatform.Domain.Shared.Exceptions;

namespace BrokeragePlatform.Domain.Entities.Market;
/// <summary>
/// اطلاعات بازارها
/// </summary>
public class Market
{
    public int Id { get;private set; }

    public string Code { get; private set; }

    public int MarketIdMarketSimulator { get;private set; }

    public string Name { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public AddByType AddByType { get; set; }


    protected Market() { }

    private void Active() => this.IsActive = true;

    private void DeActive() => this.IsActive = false;


    public static Market CreateMarket(int marketIdMarketSimulator ,string code , string name , bool isActive = true)
    {
        var market = new Market();
        market.MarketIdMarketSimulator = marketIdMarketSimulator;
        market.SetCode(code);
        market.SetName(name);
        market.IsActive = isActive;
        market.CreatedAt = DateTime.UtcNow;
        return market;
    }


    public Market(string code, string name, bool isActive = true)
    {
        var market = new Market();
        market.SetCode(code);
        market.SetName(name);
        market.IsActive = isActive;
        market.CreatedAt = DateTime.UtcNow;
    }

    
    private void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("کد بازار نمیتواند خالی باشد");
        }

        Code = code.Trim();

    }
    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("نام بازار نمیتواند خالی باشد");
        }
        Name = name;
    }


}

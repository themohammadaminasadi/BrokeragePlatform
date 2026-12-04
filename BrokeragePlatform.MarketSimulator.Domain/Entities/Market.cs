
using BrokeragePlatform.MarketSimulator.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Net.NetworkInformation;
using System.Text;
using System.Transactions;


namespace BrokeragePlatform.MarketSimulator.Domain.Entities;
/// <summary>
/// اطلاعات بازارها
/// </summary>
public class Market
{
    public int Id { get;private set; }

    public string Code { get; private set; }

    public string Name { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private readonly List<MarketSession> _marketSessions = new();
    public IReadOnlyCollection<MarketSession> MarketSessions =>
        _marketSessions.AsReadOnly();

    protected Market() { }

    private void Active() => this.IsActive = true;

    private void DeActive() => this.IsActive = false;


    public Market(int id , string name)
    {
        Id = id;
        Name = name;
        IsActive = true;
        CreatedAt = DateTime.Now;
    }

    public static MarketSession OpenMarket(DateOnly tradingDate,
       TimeOnly startTime,
       TimeOnly endTime)
    {
        MarketSession marketSession = new MarketSession(tradingDate, startTime, endTime);
        marketSession.Status = MarketSessionStatus.Open;
        return marketSession;
    }

    public MarketSession GetMarketSession(DateOnly date)
    {
        return _marketSessions.FirstOrDefault(x => x.TradingDate == date) ??
            throw new System.Exception("روز مورد نظر برای معامله یافت نشد");
        //Should Be Check IsActive Holidy ??? 
    }

    public void CloseMarket(DateOnly day)
    {
        var marketSession = GetMarketSession(day);
        marketSession.Close(day);
    }

    public void CancelledMarket(DateOnly day)
    {
        var marketSession = GetMarketSession(day);
        marketSession.Cancelled(day);
    }

    public void Suspended(DateOnly day)
    {
        var marketSession = GetMarketSession(day);

        marketSession.Suspended(day);

    }

    
    public MarketSession GetSession(int sessionId)
    {
        return _marketSessions.FirstOrDefault(x => x.Id == sessionId);  
    }

    public MarketSession CreateMarketSession(
        DateOnly tradingDate,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        if (!IsActive)
            throw new DomainException(
                "امکان ایجاد روز کاری برای بازار غیرفعال وجود ندارد");

        if (_marketSessions.Any(x =>
            x.TradingDate == tradingDate &&
            startTime < x.EndTime &&
            endTime > x.StartTime))
        {
            throw new DomainException(
                "بازه زمانی این بازار با بازه ی زمانی بازار دیگری تداخل دارد");
        }

        var session = new MarketSession(
            tradingDate,
            startTime,
            endTime);

        _marketSessions.Add(session);

        return session;
    }

    public void OpenMarket(DateOnly date,TimeOnly openTime)
    {
       var MarketSession= _marketSessions.FirstOrDefault(x => x.TradingDate == date);

        if (MarketSession.Status != MarketSessionStatus.Scheduled)
            throw new DomainException("این جلسه را نمیتوان باز کرد");

        MarketSession.Status = MarketSessionStatus.Open;
        MarketSession.Opend = openTime;
    }

    public static Market CreateMarket(string code , string name , bool isActive = true)
    {
        var market = new Market();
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
        if (!string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("کد بازار نمیتواند خالی باشد");
        }

        Code = code.Trim();

    }
    private void SetName(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("نام بازار نمیتواند خالی باشد");
        }
        Name = name;
    }


}

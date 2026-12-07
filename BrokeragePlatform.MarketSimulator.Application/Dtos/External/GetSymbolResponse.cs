using BrokeragePlatform.MarketSimulator.Domain.Enums.Symbol;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Text.Json.Serialization;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.External;

public class GetSymbolResponse
{
    /// <summary>
    /// کد نماد
    /// </summary>
    public string instrumentId { get; set; } 
    /// <summary>
    /// نام نماد
    /// </summary>
    public string instrumentName { get;set; }
    /// <summary>
    /// آدی مارکت
    /// </summary>
    public int marketid { get; set; }
    
    /// <summary>
    /// نام مارکت
    /// </summary>
    public string marketname { get; set; }


    /// <summary>
    /// نام شرکت
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("companyNamePersian")]
    public string companyNamePersian { get; set; }
    /// <summary>
    /// وضعیت نماد
    /// </summary>
    public string statename { get; set; }
    /// <summary>
    /// قیمت شروع 
    /// </summary>
    [JsonPropertyName("minValue")]
    public long FromPrice { get; set; }

    [JsonPropertyName("maxValue")]
    public long ToPrice { get; set; }


    [JsonPropertyName("lastPrice")]
    public MarketField<long>? LastPrice { get; init; }

}

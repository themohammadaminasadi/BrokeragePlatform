using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Application.Dtos.Investor;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.Application.Interfaces;

namespace BrokeragePlatform.Infrastructure.Services;

public class InvestorService : IInvestorService
{
    private readonly AppllicationDbContext _context;
    public InvestorService(AppllicationDbContext context)
    {
        _context = context;
    }
    public async Task<string> Add(IndividualInvestor investor)
    {
        var InvestorIdividual =  Investor.CreateIndividualInvestor
            (investor.FirstName, investor.LastName, investor.NationalCode);
        
        _context.Investors.Add(InvestorIdividual);

        await _context.SaveChangesAsync();

        return "";
    }

    public async Task<Investor> Get(Guid id)
    {
        var Investor = await _context.Investors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (Investor is null)
        {
            throw new InvalidOperationException("سرمایه گذاری یافت نشد");
        }
        return Investor;
    }

    public async Task<bool> Delete(Guid id)
    {
        var Investor = await _context.Investors.FirstOrDefaultAsync(x => x.Id == id);
        if (Investor is null)
        {
            throw new InvalidDataException("سرمایه گذاری یافت نشد");
        }
        _context.Remove(Investor);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Investor>> GetAll()
    {
        return await _context.Investors.AsNoTracking().ToListAsync();
    }

    public async Task<bool> DeActive(Guid id)
    {
        var Investor = await _context.Investors.FirstOrDefaultAsync(x => x.Id == id);
        if (Investor is null)
        {
            throw new Exception("سرمایه گذاری یافت نشد");
        }
        Investor.DeActive();

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Active(Guid id)
    {
        var Investor = await _context.Investors.FirstOrDefaultAsync(x => x.Id == id);
        if (Investor is null)
        {
            throw new InvalidDataException("سرمایه گذاری یافت نشد");
        }
        Investor.Active();

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Investor> AddLegalInvestor(AddLegal investor)
    {
        var Legal = Investor.CreateLegalInvestor(investor.CompanyName, investor.NationalIdentifier, investor.RegisterationNumber);

        _context.Investors.Add(Legal);  

        await _context.SaveChangesAsync();

        return Legal;
    }

    public async Task<Investor> AddIndividualInvestor(AddIndividual investor)
    {
        var Individual = Investor.CreateIndividualInvestor(investor.FirstName, investor.LastName, investor.NationalCode);

        _context.Investors.Add(Individual);

        await _context.SaveChangesAsync();

        return Individual;
    }

    public async Task<List<IndividualInvestor>> GetAllIndividuals()
    {
        return await _context.Investors
            .AsNoTracking()
            .OfType<IndividualInvestor>()
            .ToListAsync();
    }

    public async Task<List<LegalInvestor>> GetAllLegals()
    {
        return await _context.Investors
            .AsNoTracking()
            .OfType<LegalInvestor>()
            .ToListAsync();
    }

    public async Task<bool> ExistsInvestor(Guid id)
    {
        return await _context.Investors.AnyAsync(x=> x.Id == id);   
    }

    public async Task<bool> IsActive(Guid id)
    {
        return await _context.Investors.AnyAsync (x=> x.Id == id && x.IsActive);
    }
}


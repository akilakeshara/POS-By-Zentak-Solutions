using Microsoft.EntityFrameworkCore;
using PosApp.Data;
using PosApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.Services;

public class ShiftService : IShiftService
{
    private readonly ApplicationDbContext _context;

    public ShiftService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Shift> OpenShiftAsync(int userId, decimal openingFloat)
    {
        var active = await GetActiveShiftAsync(userId);
        if (active != null)
        {
            throw new InvalidOperationException("User already has an active shift.");
        }

        var shift = new Shift
        {
            UserId = userId,
            OpeningFloat = openingFloat,
            StartTime = DateTime.Now,
            Status = "Open"
        };

        _context.Shifts.Add(shift);
        await _context.SaveChangesAsync();
        return shift;
    }

    public async Task CloseShiftAsync(int shiftId, decimal actualCash)
    {
        var shift = await _context.Shifts.FindAsync(shiftId);
        if (shift == null || shift.Status == "Closed")
        {
            throw new InvalidOperationException("Shift not found or already closed.");
        }

        // Calculate Expected Cash: 
        // Opening Float + Total Cash Sales - Total Cash Returns + Pay Ins - Pay Outs
        // Wait, for now we will just query Orders where UserId = shift.UserId and OrderDate >= shift.StartTime and PaymentMethod == "Cash".
        // Wait, Order doesn't have a UserId! Let's update Order model to have UserId eventually, but right now we only have 1 active user at a time on this machine.
        // I will calculate expected based on CashAmount in Orders for the shift duration.

        var cashSales = await _context.Orders
            .Where(o => o.OrderDate >= shift.StartTime && o.Status != "Voided")
            .SumAsync(o => o.CashAmount);

        var cashTransactions = await GetTransactionsForShiftAsync(shiftId);
        var payIns = cashTransactions.Where(t => t.Type == "Pay In").Sum(t => t.Amount);
        var payOuts = cashTransactions.Where(t => t.Type == "Pay Out").Sum(t => t.Amount);

        // Not handling refunds yet in this calculation as they are not fully tracked for cash drawer yet
        shift.ExpectedCashAmount = shift.OpeningFloat + cashSales + payIns - payOuts;
        
        shift.ActualCashAmount = actualCash;
        shift.EndTime = DateTime.Now;
        shift.Status = "Closed";

        _context.Shifts.Update(shift);
        await _context.SaveChangesAsync();
    }

    public async Task<Shift?> GetActiveShiftAsync(int userId)
    {
        return await _context.Shifts
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == "Open");
    }

    public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
    {
        return await _context.Shifts
            .Include(s => s.User)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    public async Task AddCashTransactionAsync(int shiftId, string type, decimal amount, string reason)
    {
        var transaction = new CashTransaction
        {
            ShiftId = shiftId,
            Type = type,
            Amount = amount,
            Reason = reason,
            Timestamp = DateTime.Now
        };

        _context.CashTransactions.Add(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<CashTransaction>> GetTransactionsForShiftAsync(int shiftId)
    {
        return await _context.CashTransactions
            .Where(t => t.ShiftId == shiftId)
            .OrderBy(t => t.Timestamp)
            .ToListAsync();
    }
}

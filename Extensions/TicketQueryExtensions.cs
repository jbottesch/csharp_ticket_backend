using TicketApi.DTOs;
using TicketApi.Models;
using Microsoft.EntityFrameworkCore;


public static class TicketQueryExtensions
{
    public static IQueryable<Ticket> ApplyFilters(
        this IQueryable<Ticket> query,
        TicketQueryDto filters)
    {
        if (filters.Status != null && filters.Status.Any())
        {
            query = query.Where(t => filters.Status.Contains(t.Status));
        }

        if (filters.Priority != null && filters.Priority.Any())
        {
            query = query.Where(t => filters.Priority.Contains(t.Priority));
        }
        if (!string.IsNullOrEmpty(filters.Sort))
        {
            var isDescending = filters.Sort.StartsWith("-");
            var field = isDescending
                ? filters.Sort.Substring(1).ToLower()
                : filters.Sort.ToLower();

            query = field switch
            {
                "title" => isDescending
                    ? query.OrderByDescending(t => EF.Functions.Collate(t.Title, "NOCASE"))
                    : query.OrderBy(t => EF.Functions.Collate(t.Title, "NOCASE")),

                "description" => isDescending
                    ? query.OrderByDescending(t => EF.Functions.Collate(t.Description, "NOCASE"))
                    : query.OrderBy(t => EF.Functions.Collate(t.Description, "NOCASE")),

                "createdat" => isDescending
                    ? query.OrderByDescending(t => t.CreatedAt)
                    : query.OrderBy(t => t.CreatedAt),

                "priority" => isDescending
                    ? query.OrderByDescending(t => t.Priority)
                    : query.OrderBy(t => t.Priority),

                "status" => isDescending
                    ? query.OrderByDescending(t => t.Status)
                    : query.OrderBy(t => t.Status),

                _ => query
            };
        }

        return query;
    }
}
using Microsoft.EntityFrameworkCore;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Persistence;

public sealed class ApplicationReadDbContext(DbContextOptions options) : ApplicationDbContext(options);
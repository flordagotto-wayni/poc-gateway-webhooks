using Microsoft.EntityFrameworkCore;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Persistence;

public sealed class ApplicationWriteDbContext(DbContextOptions options) : ApplicationDbContext(options);
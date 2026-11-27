using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using DN_11.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();

var requests = new ConcurrentDictionary<int, ServiceRequest>();
var nextId = 4;

requests[1] = new ServiceRequest { Id = 1, StudentName = "Brij Sheth", EnrollmentNo = "92400120404", Email = "brij@example.com", Category = "IT Support", Subject = "Wi-Fi connectivity issue", Description = "Unable to connect to the campus Wi-Fi in the library reading area.", Priority = "High", Status = "In Progress", CreatedAt = DateTime.Now.AddDays(-2), AdminRemark = "Network team is checking the access point." };
requests[2] = new ServiceRequest { Id = 2, StudentName = "Dhyey Joshi", EnrollmentNo = "92400120405", Email = "dhyey@example.com", Category = "Maintenance", Subject = "Classroom projector not working", Description = "The projector in classroom C-204 does not turn on.", Priority = "Medium", Status = "Submitted", CreatedAt = DateTime.Now.AddDays(-1) };
requests[3] = new ServiceRequest { Id = 3, StudentName = "Jenil Delvadiya", EnrollmentNo = "92400120406", Email = "jenil@example.com", Category = "Library", Subject = "Request to renew a book", Description = "Please help renew the borrowed data structures textbook.", Priority = "Low", Status = "Resolved", CreatedAt = DateTime.Now.AddDays(-4), AdminRemark = "Renewal completed." };

app.MapGet("/api/health", () => Results.Ok(new { status = "Healthy", application = "DN-11 Smart Campus Service Portal" }));

app.MapGet("/api/requests", (string? search, string? status, string? category) =>
{
    IEnumerable<ServiceRequest> result = requests.Values.OrderByDescending(x => x.CreatedAt);
    if (!string.IsNullOrWhiteSpace(search))
        result = result.Where(x => $"{x.Id} {x.StudentName} {x.EnrollmentNo} {x.Subject} {x.Category}".Contains(search, StringComparison.OrdinalIgnoreCase));
    if (!string.IsNullOrWhiteSpace(status) && status != "All")
        result = result.Where(x => x.Status == status);
    if (!string.IsNullOrWhiteSpace(category) && category != "All")
        result = result.Where(x => x.Category == category);
    return Results.Ok(result);
});

app.MapGet("/api/requests/{id:int}", (int id) =>
    requests.TryGetValue(id, out var item) ? Results.Ok(item) : Results.NotFound(new { message = "Service request not found." }));

app.MapPost("/api/requests", (ServiceRequest request) =>
{
    var errors = Validate(request);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    if (request.Category is not ("IT Support" or "Maintenance" or "Library" or "Hostel" or "Transport" or "Other"))
        return Results.BadRequest(new { message = "Invalid service category." });
    request.Id = Interlocked.Increment(ref nextId) - 1;
    request.Status = "Submitted";
    request.Priority = request.Priority is "Low" or "Medium" or "High" ? request.Priority : "Medium";
    request.CreatedAt = DateTime.Now;
    requests[request.Id] = request;
    return Results.Created($"/api/requests/{request.Id}", request);
});

app.MapPut("/api/requests/{id:int}", (int id, UpdateRequest update) =>
{
    if (!requests.TryGetValue(id, out var existing)) return Results.NotFound(new { message = "Service request not found." });
    if (update.Status is not ("Submitted" or "In Progress" or "Resolved" or "Rejected"))
        return Results.BadRequest(new { message = "Invalid status." });
    if (update.Priority is not ("Low" or "Medium" or "High"))
        return Results.BadRequest(new { message = "Invalid priority." });
    existing.Status = update.Status;
    existing.Priority = update.Priority;
    existing.AdminRemark = update.AdminRemark;
    requests[id] = existing;
    return Results.Ok(existing);
});

app.MapDelete("/api/requests/{id:int}", (int id) =>
    requests.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound(new { message = "Service request not found." }));

app.MapGet("/api/dashboard", () =>
{
    var all = requests.Values.ToList();
    return Results.Ok(new
    {
        total = all.Count,
        submitted = all.Count(x => x.Status == "Submitted"),
        inProgress = all.Count(x => x.Status == "In Progress"),
        resolved = all.Count(x => x.Status == "Resolved"),
        highPriority = all.Count(x => x.Priority == "High")
    });
});

app.Run();

static Dictionary<string, string[]> Validate(ServiceRequest request)
{
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(request, new ValidationContext(request), results, true);
    return results
        .SelectMany(x => x.MemberNames.Select(member => new { member, error = x.ErrorMessage ?? "Invalid value." }))
        .GroupBy(x => x.member)
        .ToDictionary(g => g.Key, g => g.Select(x => x.error).ToArray());
}

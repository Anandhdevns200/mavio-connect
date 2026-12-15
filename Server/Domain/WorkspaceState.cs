using Microsoft.VisualBasic.FileIO;

namespace Mavio.Connect.Domain;

public sealed record Customer(string Id, string Name, string Segment);
public sealed record Contact(string Id, string Customer, string Name, string Email);
public sealed record Lead(string Id, string Name, string Company, string Source, string Status);
public sealed record Opportunity(string Id, string Customer, string Name, decimal Value, string Stage, string CloseDate);
public sealed record TaskEntry(string Id, string Customer, string Title, string Due, string Type, bool Complete);
public sealed record Interaction(string Id, string Customer, string Channel, string Note, DateTimeOffset At);

public sealed class WorkspaceState
{
    public static readonly string[] Stages = ["Qualified", "Proposal", "Negotiation", "Won", "Lost"];
    private static readonly Dictionary<string, decimal> Weights = new() { ["Qualified"] = .25m, ["Proposal"] = .50m, ["Negotiation"] = .75m, ["Won"] = 1, ["Lost"] = 0 };
    public List<Customer> Customers { get; init; } = [];
    public List<Contact> Contacts { get; init; } = [];
    public List<Lead> Leads { get; init; } = [];
    public List<Opportunity> Opportunities { get; init; } = [];
    public List<TaskEntry> Tasks { get; init; } = [];
    public List<Interaction> Interactions { get; init; } = [];
    public List<Activity> Audit { get; init; } = [];

    public static WorkspaceState Seed(DateTimeOffset now)
    {
        var workspace = new WorkspaceState();
        workspace.Customers.AddRange([new("C1", "Northstar Supply", "Distribution"), new("C2", "Blue Finch Studio", "Professional services"), new("C3", "Cedar Works", "Manufacturing")]);
        workspace.Contacts.AddRange([new("P1", "C1", "Jamie Rao", "jamie@example.test"), new("P2", "C2", "Morgan Reed", "morgan@example.test")]);
        workspace.Leads.AddRange([new("L1", "Robin Chen", "Willow Retail", "Referral", "New"), new("L2", "Avery Shah", "Harbor Freightworks", "Web enquiry", "Contacted")]);
        var next = now.AddDays(20).ToString("yyyy-MM-dd");
        workspace.Opportunities.AddRange([
            new("O1", "C1", "Regional rollout", 28000, "Negotiation", next),
            new("O2", "C2", "Service renewal", 12500, "Proposal", next),
            new("O3", "C3", "Pilot deployment", 18000, "Qualified", next),
            new("O4", "C1", "Enablement package", 6000, "Won", now.ToString("yyyy-MM-dd"))
        ]);
        workspace.Tasks.Add(new("T1", "C1", "Confirm rollout schedule", now.AddDays(3).ToString("yyyy-MM-dd"), "Follow-up", false));
        workspace.Interactions.Add(new("I1", "C1", "Call", "Discussed the rollout schedule and decision timeline.", now.AddHours(-6)));
        workspace.Record("Workspace initialized", "Fictional CRM records", now);
        return workspace;
    }

    public void Apply(string action, Dictionary<string, string> data, DateTimeOffset now)
    {
        if (Audit.Count >= 2000) throw new ProductConflict("Demo activity limit reached. Reset the workspace to continue.");
        var id = data.Text("id", 80, true);
        switch (action)
        {
            case "customer":
                var name = data.Text("name");
                EnsureUniqueCustomer(name, id);
                Save(Customers, id, x => x.Id, key => new Customer(key, name, data.Text("segment")));
                Record("Customer saved", name, now);
                break;
            case "contact":
                var email = data.Text("email", 254);
                if (!System.Net.Mail.MailAddress.TryCreate(email, out var parsed) || parsed.Address != email)
                    throw new ProductConflict("Enter a valid contact email.");
                var customer = CustomerId(data);
                if (Contacts.Any(x => x.Id != id && x.Customer == customer && x.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                    throw new ProductConflict("This customer already has that contact.");
                Save(Contacts, id, x => x.Id, key => new Contact(key, customer, data.Text("name"), email));
                Record("Contact saved", email, now);
                break;
            case "lead":
                var status = Choice(data, "status", ["New", "Contacted", "Qualified", "Closed"]);
                Save(Leads, id, x => x.Id, key => new Lead(key, data.Text("name"), data.Text("company"), data.Text("source"), status));
                Record("Lead saved", data.Text("name"), now);
                break;
            case "opportunity":
                var stage = Choice(data, "stage", Stages);
                Save(Opportunities, id, x => x.Id, key => new Opportunity(key, CustomerId(data), data.Text("name"), data.Money("value"), stage, Date(data, "closeDate")));
                Record("Opportunity saved", data.Text("name"), now);
                break;
            case "stage":
                var index = Find(Opportunities, id, x => x.Id);
                var sale = Opportunities[index];
                var next = Choice(data, "stage", Stages);
                Opportunities[index] = sale with { Stage = next };
                Record("Pipeline stage changed", $"{sale.Name} · {sale.Stage} → {next}", now);
                break;
            case "task":
                var type = Choice(data, "type", ["Follow-up", "Task"]);
                Save(Tasks, id, x => x.Id, key => new TaskEntry(key, CustomerId(data), data.Text("title"), Date(data, "due"), type,
                    id != "" && Tasks[Find(Tasks, id, x => x.Id)].Complete));
                Record(type + " saved", data.Text("title"), now);
                break;
            case "complete":
                var taskIndex = Find(Tasks, id, x => x.Id);
                var task = Tasks[taskIndex];
                Tasks[taskIndex] = task with { Complete = !task.Complete };
                Record(task.Complete ? "Task reopened" : "Task completed", task.Title, now);
                break;
            case "interaction":
                Save(Interactions, "", x => x.Id, key => new Interaction(key, CustomerId(data), Choice(data, "channel", ["Call", "Email", "Meeting", "Note"]), data.Text("note", 1000), now));
                Record("Interaction added", CustomerName(CustomerId(data)), now);
                break;
            case "import":
                Import(data.Text("csv", 25000), now);
                break;
            default: throw new ProductConflict("Unknown Connect action.");
        }
    }

    private void Import(string csv, DateTimeOffset now)
    {
        try
        {
            using var parser = new TextFieldParser(new StringReader(csv)) { HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = true };
            parser.SetDelimiters(",");
            var header = parser.ReadFields();
            if (header is null || header.Length != 2 || !header[0].Equals("Name", StringComparison.OrdinalIgnoreCase) ||
                !header[1].Equals("Segment", StringComparison.OrdinalIgnoreCase))
                throw new ProductConflict("CSV must start with the Name,Segment header.");
            var count = 0;
            while (!parser.EndOfData)
            {
                var row = parser.ReadFields();
                if (row is not { Length: 2 } || count == 100) throw new ProductConflict("Import up to 100 customer rows with two fields each.");
                var fields = new Dictionary<string, string> { ["name"] = row[0], ["segment"] = row[1] };
                var name = fields.Text("name");
                EnsureUniqueCustomer(name, "");
                Save(Customers, "", x => x.Id, key => new Customer(key, name, fields.Text("segment")));
                count++;
            }
            if (count == 0) throw new ProductConflict("Add at least one customer row.");
            Record("Customers imported", count + " customer records", now);
        }
        catch (MalformedLineException) { throw new ProductConflict("The CSV contains an invalid quoted field."); }
    }

    private void EnsureUniqueCustomer(string name, string id)
    {
        if (Customers.Any(x => x.Id != id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            throw new ProductConflict("A customer already uses that name.");
    }

    private string CustomerId(Dictionary<string, string> data)
    {
        var id = data.Text("customer");
        _ = Find(Customers, id, x => x.Id);
        return id;
    }

    private string CustomerName(string id) => Customers.First(x => x.Id == id).Name;
    private void Record(string action, string detail, DateTimeOffset at) => Audit.Add(new(at, action, detail));

    private static string Choice(Dictionary<string, string> data, string key, string[] choices)
    {
        var answer = data.Text(key);
        return choices.Contains(answer) ? answer : throw new ProductConflict($"Choose a valid {key}.");
    }

    private static string Date(Dictionary<string, string> data, string key)
    {
        var answer = data.Text(key);
        return DateOnly.TryParseExact(answer, "yyyy-MM-dd", out _) ? answer : throw new ProductConflict($"Enter a valid {key} date.");
    }

    private static int Find<T>(List<T> records, string id, Func<T, string> key)
    {
        var index = records.FindIndex(x => key(x) == id);
        return index >= 0 ? index : throw new ProductConflict("Record was not found.");
    }

    private static void Save<T>(List<T> records, string id, Func<T, string> key, Func<string, T> create)
    {
        if (id != "") records[Find(records, id, key)] = create(id);
        else
        {
            if (records.Count >= 300) throw new ProductConflict("Demo record limit reached.");
            records.Add(create(Guid.NewGuid().ToString()));
        }
    }

    public Dashboard View() => new(
        [new("Customers", Customers.Count.ToString(), "Active relationships"),
         new("Open opportunities", Opportunities.Count(x => x.Stage is not ("Won" or "Lost")).ToString(), "Across the sales pipeline"),
         new("Weighted forecast", "$" + Input.Number(Opportunities.Where(x => x.Stage is not ("Won" or "Lost")).Sum(x => x.Value * Weights[x.Stage])), "Open value × stage probability"),
         new("Open tasks", Tasks.Count(x => !x.Complete).ToString(), "Follow-ups and tasks")],
        Stages.Select(stage => new ChartDatum(stage, Opportunities.Count(x => x.Stage == stage))).ToArray(),
        new()
        {
            ["customers"] = Customers.Select(x => Input.Row(x.Id, ("name", x.Name), ("segment", x.Segment))).ToArray(),
            ["contacts"] = Contacts.Select(x => Input.Row(x.Id, ("name", x.Name), ("customer", x.Customer), ("company", CustomerName(x.Customer)), ("email", x.Email))).ToArray(),
            ["leads"] = Leads.Select(x => Input.Row(x.Id, ("name", x.Name), ("company", x.Company), ("source", x.Source), ("status", x.Status))).ToArray(),
            ["opportunities"] = Opportunities.Select(x => Input.Row(x.Id, ("name", x.Name), ("customer", x.Customer), ("company", CustomerName(x.Customer)),
                ("value", Input.Number(x.Value)), ("stage", x.Stage), ("closeDate", x.CloseDate), ("weighted", Input.Number(x.Value * Weights[x.Stage])))).ToArray(),
            ["tasks"] = Tasks.Select(x => Input.Row(x.Id, ("title", x.Title), ("customer", x.Customer), ("company", CustomerName(x.Customer)), ("due", x.Due),
                ("type", x.Type), ("status", x.Complete ? "Complete" : "Open"))).ToArray(),
            ["interactions"] = Interactions.AsEnumerable().Reverse().Select(x => Input.Row(x.Id, ("company", CustomerName(x.Customer)), ("channel", x.Channel),
                ("note", x.Note), ("when", x.At.ToString("u")))).ToArray(),
            ["audit"] = Audit.AsEnumerable().Reverse().Select((x, i) => Input.Row(i.ToString(), ("action", x.Action), ("details", x.Detail), ("when", x.At.ToString("u")))).ToArray()
        },
        new() { ["customer"] = Customers.Select(x => new Option(x.Id, x.Name)).ToArray(), ["stage"] = Stages.Select(x => new Option(x, x)).ToArray() },
        new());

    public string Export() => "Opportunity,Customer,Stage,Value,Weighted,Close date\r\n" + string.Join("\r\n",
        Opportunities.Select(x => string.Join(',', new[] { x.Name, CustomerName(x.Customer), x.Stage, Input.Number(x.Value), Input.Number(x.Value * Weights[x.Stage]), x.CloseDate }.Select(Input.Csv))));
}

using Mavio.Connect.Domain;

var now = DateTimeOffset.UtcNow;
var state = WorkspaceState.Seed(now);
state.Apply("import", new() { ["csv"] = "Name,Segment\n\"Meridian, Ltd\",Retail" }, now);
Check(state.Customers.Any(x => x.Name == "Meridian, Ltd"), "Quoted CSV name must be preserved.");
Reject(() => state.Apply("customer", new() { ["name"] = "meridian, ltd", ["segment"] = "Retail" }, now));
var opportunity = state.Opportunities[0];
state.Apply("stage", new() { ["id"] = opportunity.Id, ["stage"] = "Won" }, now);
Check(state.Opportunities[0].Stage == "Won" && state.View().Chart.Single(x => x.Label == "Won").Value == 2, "Pipeline transition must update reporting.");
Reject(() => state.Apply("stage", new() { ["id"] = opportunity.Id, ["stage"] = "Invented stage" }, now));
state.Apply("complete", new() { ["id"] = state.Tasks[0].Id }, now);
Check(state.Tasks[0].Complete, "Completing a follow-up must update its status.");
Check(state.Export().Contains("Regional rollout"), "Sales export must include the opportunity.");
Console.WriteLine("Connect domain tests passed.");

static void Check(bool result, string message) { if (!result) throw new Exception(message); }
static void Reject(Action action)
{
    try { action(); }
    catch (ProductConflict) { return; }
    throw new Exception("Invalid CRM operation was accepted.");
}

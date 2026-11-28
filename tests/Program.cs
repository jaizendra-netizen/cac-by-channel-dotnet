using OneGTMLab.CacByChannel;
var fail = 0;
void Check(string name, bool ok) { Console.WriteLine((ok ? "ok   " : "FAIL ") + name); if (!ok) fail++; }
bool Near(double? a, double b) => a is not null && Math.Abs(a.Value - b) < 1e-9;
var ch = Cac.ParseCsv("channel,spend,new_customers\nseo,3000,6\npaid,9000,6\nseo,1000,2\nevents,5000,0\n");
Check("rows merged", ch.Count == 3 && ch.Single(c => c.Name == "seo").NewCustomers == 8);
Check("cac", Near(ch.Single(c => c.Name == "seo").Cac, 500) && Near(ch.Single(c => c.Name == "paid").Cac, 1500));
Check("no customers has no cac", ch.Single(c => c.Name == "events").Cac is null);
var rank = Cac.Rank(ch).Select(c => c.Name).ToArray();
Check("cheapest first, no-customer last", rank.SequenceEqual(new[] { "seo", "paid", "events" }));
Check("blended", Near(Cac.Blended(ch), 18000.0 / 14));
Check("blended with nobody", Cac.Blended(new[] { new Channel("x", 10, 0) }) is null);
Check("target flag", Cac.Format(ch, 1000).Contains("over target"));
Check("missing column", Throws(() => Cac.ParseCsv("channel,spend\na,1\n")));
Check("bad number", Throws(() => Cac.ParseCsv("channel,spend,new_customers\na,x,1\n")));
Check("negative", Throws(() => Cac.ParseCsv("channel,spend,new_customers\na,-5,1\n")));
static bool Throws(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }
return fail;

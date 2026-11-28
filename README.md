# OneGTMLab.CacByChannel

.NET library and command line tool (cacbychannel). Give it a CSV of spend and new customers per channel and it prints the customer acquisition cost of each channel, cheapest first, each channel's share of spend and of customers, and the blended CAC. A channel that won nobody is shown with no CAC and sorted last. Rows of one channel are added together.

Part of the [OneGTMLab](https://www.onegtmlab.dev) free GTM tools. Background on the idea: [demand generation](https://www.onegtmlab.dev/glossary/demand-generation).

## Install

```
dotnet tool install --global OneGTMLab.CacByChannel
# or as a library: dotnet add package OneGTMLab.CacByChannel
```

## Use

CSV columns: channel, spend, new_customers. Add --target 1500 to mark channels whose CAC is above a number you choose.

```
$ dotnet run --project src/OneGTMLab.CacByChannel -- sample.csv --target 1500
channel                spend  customers      CAC  spend share  cust share
Partner referrals      2,500          4      625         5.1%       14.3%
Content and SEO        6,200          9      689        12.7%       32.1%
Outbound email         8,400          7    1,200        17.2%       25.0%
Webinars               4,800          2    2,400         9.8%        7.1%  over target
LinkedIn ads          15,000          6    2,500        30.7%       21.4%  over target
Conferences           12,000          0        -        24.5%        0.0%  over target
blended               48,900         28    1,746
```

## Test

```
dotnet run --project tests
```

Offline, no network calls, no dependencies beyond the language runtime. MIT licensed.

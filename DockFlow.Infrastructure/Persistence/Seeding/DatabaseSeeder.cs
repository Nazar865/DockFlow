using DockFlow.Application.Domain.Entities;
using DockFlow.Application.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DockFlow.Infrastructure.Persistence.Seeding;

public sealed class DatabaseSeeder(ApplicationDbContext db)
{
    private static readonly string[] Destinations =
        ["Toronto, ON", "Detroit, MI", "Calgary, AB", "Brampton, ON", "Chicago, IL", "Montreal, QC", "Buffalo, NY"];

    private sealed record Lookups(
        Company Company,
        Hub Markham,
        Hub Toronto,
        AppUser[] Users,
        Carrier[] Carriers,
        Carrier RWay,
        Carrier SelfPickup,
        Carrier TForce,
        Carrier Schneider,
        UnitType Standard,
        UnitType Xl,
        Supply Straps,
        Supply Corners,
        Supply ShrinkWrap);

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await db.Orders.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var lookups = CreateLookups();

        var orders = new List<Order>();
        AddFeaturedOrders(orders, lookups, now);
        AddHistoricalOrders(orders, lookups, now);

        db.Orders.AddRange(orders);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static Lookups CreateLookups()
    {
        var rway = new Carrier { Name = "R-way Transport Inc.", Phone = "+1 647 555 0199" };
        var selfPickup = new Carrier { Name = "Self pickup" };
        var tforce = new Carrier { Name = "TForce" };
        var schneider = new Carrier { Name = "Schneider" };

        return new Lookups(
            Company: new Company { Name = "R-way Transport", Balance = 1250m },
            Markham: new Hub { Name = "Markham", Province = "ON" },
            Toronto: new Hub { Name = "Toronto", Province = "ON" },
            Users:
            [
                new AppUser { Name = "User 1", Initials = "U1", Role = UserRole.Admin },
                new AppUser { Name = "User 2", Initials = "U2", Role = UserRole.Dispatcher },
                new AppUser { Name = "User 3", Initials = "U3", Role = UserRole.Dispatcher },
                new AppUser { Name = "User 4", Initials = "U4", Role = UserRole.Dispatcher }
            ],
            Carriers: [rway, selfPickup, tforce, schneider],
            RWay: rway,
            SelfPickup: selfPickup,
            TForce: tforce,
            Schneider: schneider,
            Standard: new UnitType { Name = "Standard", Dimensions = "48×40" },
            Xl: new UnitType { Name = "XL" },
            Straps: new Supply { Sku = "Straps 12", Category = "Securement" },
            Corners: new Supply { Sku = "Corners 50", Category = "Edge protect" },
            ShrinkWrap: new Supply { Sku = "Shrink wrap 120g", Category = "Wrap" });
    }

    private static void AddFeaturedOrders(List<Order> orders, Lookups l, DateTime now)
    {
        var today = now.Date;

        var consolidationInProgress = NewOrder(
            "FR001676", OrderType.Consolidation, OrderStatus.InProgress, today.AddHours(9),
            "Toronto, ON", l.Markham, l.Users[0], l, l.RWay);
        consolidationInProgress.DriverName = "User 5";
        consolidationInProgress.ConsolidatedTrailers = 2;
        consolidationInProgress.NextAction = "Loading";
        consolidationInProgress.NextActionDueAtUtc = now.AddHours(2).AddMinutes(14);
        AddReferences(consolidationInProgress, ("REF-1001", 7), ("REF-1003", 5), ("REF-1002", 6));
        consolidationInProgress.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 15 });
        consolidationInProgress.CargoLines.Add(new OrderCargoLine { UnitType = l.Xl, DeclaredQuantity = 3 });
        orders.Add(consolidationInProgress);

        var crossDockNew = NewOrder(
            "FR001681", OrderType.CrossDock, OrderStatus.New, today.AddDays(1).AddHours(14),
            "Detroit, MI", l.Toronto, l.Users[1], l, l.Schneider);
        crossDockNew.Purpose = "Storage";
        crossDockNew.NextAction = "Waiting for truck";
        crossDockNew.References.Add(new OrderReference { ReferenceNumber = "REF-1004" });
        crossDockNew.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 23 });
        orders.Add(crossDockNew);

        var withAlert = NewOrder(
            "FR001674", OrderType.Consolidation, OrderStatus.InProgress, today.AddDays(1).AddHours(11),
            "Calgary, AB", l.Markham, l.Users[2], l, l.TForce);
        withAlert.ConsolidatedTrailers = 1;
        withAlert.NextAction = "Upload photo";
        AddReferences(withAlert, ("REF-1005", 11), ("REF-1006", 7));
        withAlert.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 20, ActualQuantity = 18 });
        withAlert.Alerts.Add(new OrderAlert { Message = "Photo missing for FR001674-2" });
        orders.Add(withAlert);

        var completedPickup = NewOrder(
            "FR001672", OrderType.CrossDock, OrderStatus.Completed, today.AddDays(-3).AddHours(17),
            "Brampton, ON", l.Markham, l.Users[0], l, l.SelfPickup);
        completedPickup.Purpose = "Pickup";
        completedPickup.References.Add(new OrderReference { ReferenceNumber = "REF-1007" });
        completedPickup.CargoLines.Add(new OrderCargoLine { UnitType = l.Xl, DeclaredQuantity = 10, ActualQuantity = 10 });
        completedPickup.Payments.Add(new Payment
        {
            Amount = 420m,
            InvoiceNumber = "#001812",
            PaidAtUtc = completedPickup.ScheduledAtUtc.AddDays(1)
        });
        orders.Add(completedPickup);

        var completedConsolidation = NewOrder(
            "FR001668", OrderType.Consolidation, OrderStatus.Completed, today.AddDays(-6).AddHours(10),
            "Toronto, ON", l.Markham, l.Users[3], l, l.TForce);
        completedConsolidation.ConsolidatedTrailers = 2;
        AddReferences(completedConsolidation, ("REF-1008", 10), ("REF-1009", 5), ("REF-1010", 8), ("REF-1011", 5));
        completedConsolidation.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 28, ActualQuantity = 28 });
        completedConsolidation.Payments.Add(new Payment
        {
            Amount = 980m,
            InvoiceNumber = "#001809",
            PaidAtUtc = completedConsolidation.ScheduledAtUtc.AddDays(1)
        });
        orders.Add(completedConsolidation);

        var draft = NewOrder(
            "DRAFT-003", OrderType.Consolidation, OrderStatus.Draft, today.AddDays(2).AddHours(9),
            "TBD", l.Markham, l.Users[0], l, carrier: null);
        orders.Add(draft);

        orders.Add(CreateDetailedCrossDock(l, today));

        AddActiveOrders(orders, l, now);
    }

    private static Order CreateDetailedCrossDock(Lookups l, DateTime today)
    {
        var order = NewOrder(
            "FR001383", OrderType.CrossDock, OrderStatus.InProgress, today.AddHours(9),
            "Chicago, IL", l.Markham, l.Users[1], l, l.RWay);

        order.ServiceNames = ["Transload", "Restock & Rework"];
        order.TrailerType = "Van · 53ft";
        order.TruckNumber = "TRK-4521";
        order.TrailerNumber = "TRL-8830";
        order.Dock = "Dock 12 · Bay B";
        order.AssignedTo = "User 6 (floor lead)";
        order.WarehouseNote = "Counted 12 pallets on arrival, BOL says 10. 1 pallet damaged, routed to Disposal.";
        order.CommentsCount = 1;
        order.PhotosCount = 5;
        order.NextAction = "Confirm quantity delta";
        order.RequiresClientAction = true;

        order.References.Add(new OrderReference { ReferenceNumber = "REF-1012" });
        order.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 10, ActualQuantity = 12 });

        order.Operations.Add(new OrderOperation
        {
            Name = "Unloading", IsBillable = true, TrailerNumber = "TRL-8830", Quantity = 12,
            UnitType = l.Standard, AppliedAtUtc = today.AddHours(8).AddMinutes(55), PhotosCount = 4
        });
        order.Operations.Add(new OrderOperation
        {
            Name = "Disposal", Quantity = 1, UnitType = l.Standard,
            AppliedAtUtc = today.AddHours(9).AddMinutes(10), CommentsCount = 1, PhotosCount = 2
        });
        order.Operations.Add(new OrderOperation
        {
            Name = "Restack", Quantity = 11, UnitType = l.Standard,
            AppliedAtUtc = today.AddHours(9).AddMinutes(25), PhotosCount = 1
        });
        order.Operations.Add(new OrderOperation
        {
            Name = "Loading", IsBillable = true, TrailerNumber = "TRL-8830", Quantity = 11,
            UnitType = l.Standard, AppliedAtUtc = today.AddHours(10).AddMinutes(40)
        });

        order.Supplies.Add(new OrderSupply { Supply = l.Straps, Quantity = 4, UnitPrice = 3.50m });
        order.Supplies.Add(new OrderSupply { Supply = l.Corners, Quantity = 16, UnitPrice = 1.20m });
        order.Supplies.Add(new OrderSupply { Supply = l.ShrinkWrap, Quantity = 2, UnitPrice = 14m });

        return order;
    }

    private static void AddActiveOrders(List<Order> orders, Lookups l, DateTime now)
    {
        var today = now.Date;

        var unloading = NewOrder(
            "FR001690", OrderType.CrossDock, OrderStatus.InProgress, today.AddHours(13),
            "Buffalo, NY", l.Toronto, l.Users[2], l, l.TForce);
        unloading.NextAction = "Unloading";
        unloading.NextActionDueAtUtc = now.AddHours(1).AddMinutes(30);
        unloading.References.Add(new OrderReference { ReferenceNumber = "REF-1013" });
        unloading.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 18 });
        orders.Add(unloading);

        var awaitingPickupTime = NewOrder(
            "FR001691", OrderType.Consolidation, OrderStatus.New, today.AddDays(1).AddHours(10),
            "Montreal, QC", l.Markham, l.Users[3], l, l.Schneider);
        awaitingPickupTime.NextAction = "Confirm pickup time";
        awaitingPickupTime.RequiresClientAction = true;
        awaitingPickupTime.CreatedAtUtc = now.AddDays(-1);
        AddReferences(awaitingPickupTime, ("REF-1014", 8), ("REF-1015", 8));
        awaitingPickupTime.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 14 });
        awaitingPickupTime.CargoLines.Add(new OrderCargoLine { UnitType = l.Xl, DeclaredQuantity = 2 });
        orders.Add(awaitingPickupTime);

        var upcoming = NewOrder(
            "FR001692", OrderType.CrossDock, OrderStatus.New, today.AddDays(2).AddHours(12),
            "Chicago, IL", l.Toronto, l.Users[1], l, l.SelfPickup);
        upcoming.NextAction = "Waiting for truck";
        upcoming.CreatedAtUtc = now.AddHours(-5);
        upcoming.References.Add(new OrderReference { ReferenceNumber = "REF-1016" });
        upcoming.CargoLines.Add(new OrderCargoLine { UnitType = l.Standard, DeclaredQuantity = 9 });
        orders.Add(upcoming);
    }

    private static void AddHistoricalOrders(List<Order> orders, Lookups l, DateTime now)
    {
        var today = now.Date;
        var random = new Random(42);

        var daysAgo = new List<int>();
        daysAgo.AddRange(Enumerable.Range(8, 22));
        daysAgo.AddRange(Enumerable.Range(0, 20).Select(k => 31 + k * 29 / 20));
        daysAgo.AddRange(Enumerable.Range(0, 6).Select(k => 61 + k * 9 / 6));

        var invoiceNumber = 1700;

        for (var i = 0; i < daysAgo.Count; i++)
        {
            var isConsolidation = i % 4 == 3;
            var order = NewOrder(
                $"FR00{1500 + i}",
                isConsolidation ? OrderType.Consolidation : OrderType.CrossDock,
                OrderStatus.Completed,
                today.AddDays(-daysAgo[i]).AddHours(8 + i % 9),
                Destinations[random.Next(Destinations.Length)],
                i % 3 == 0 ? l.Toronto : l.Markham,
                l.Users[i % l.Users.Length],
                l,
                l.Carriers[random.Next(l.Carriers.Length)]);

            var totalPallets = 0;
            if (isConsolidation)
            {
                var subOrders = 2 + i % 3;
                order.ConsolidatedTrailers = 1 + i % 2;

                for (var n = 1; n <= subOrders; n++)
                {
                    var pallets = random.Next(4, 13);
                    totalPallets += pallets;
                    order.References.Add(new OrderReference
                    {
                        ReferenceNumber = $"REF-{2000 + i * 10 + n}",
                        SubNumber = $"{order.Number}-{n}",
                        Pallets = pallets
                    });
                }
            }
            else
            {
                totalPallets = random.Next(5, 31);
                order.References.Add(new OrderReference { ReferenceNumber = $"REF-{2000 + i * 10}" });
            }

            order.CargoLines.Add(new OrderCargoLine
            {
                UnitType = l.Standard,
                DeclaredQuantity = totalPallets,
                ActualQuantity = totalPallets
            });

            order.Payments.Add(new Payment
            {
                Amount = 200 + random.Next(0, 100) * 10,
                InvoiceNumber = $"#00{invoiceNumber++}",
                PaidAtUtc = order.ScheduledAtUtc.AddDays(1)
            });

            orders.Add(order);
        }
    }

    private static Order NewOrder(
        string number,
        OrderType type,
        OrderStatus status,
        DateTime scheduledAtUtc,
        string destination,
        Hub hub,
        AppUser createdBy,
        Lookups lookups,
        Carrier? carrier) =>
        new()
        {
            Number = number,
            Type = type,
            Status = status,
            CreatedAtUtc = scheduledAtUtc.AddDays(-10),
            ScheduledAtUtc = scheduledAtUtc,
            Destination = destination,
            Hub = hub,
            CreatedBy = createdBy,
            Company = lookups.Company,
            Carrier = carrier
        };

    private static void AddReferences(Order order, params (string ReferenceNumber, int Pallets)[] references)
    {
        for (var i = 0; i < references.Length; i++)
        {
            order.References.Add(new OrderReference
            {
                ReferenceNumber = references[i].ReferenceNumber,
                SubNumber = $"{order.Number}-{i + 1}",
                Pallets = references[i].Pallets
            });
        }
    }
}

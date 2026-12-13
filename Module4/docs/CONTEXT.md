# Module 4 - Payment & Shipping: CONTEXT for every agent
 
## 1. Goal
.NET 8 backend for: multi-seller checkout, price calculation, payment (simulated
PayPal, COD with deposit), shipping (simulated), notifications, auto-cancelling
overdue orders. Six devs work in this repo; "Dev 1" owns Order & Checkout.
 
## 2. Solution layout (src/ and tests/)
- Module4.Core            : depends on NO project, no EF. Holds enums, errors, options,
                            DTOs (Contracts), interfaces (Abstractions), pure logic
                            (OrderStateMachine, PricingCalculator, VoucherRules).
- Module4.Infrastructure  -> Core. EF Core + SQL Server, the services that use the DB.
- Module4.Payment         -> Core (Dev 2).
- Module4.Shipping        -> Core (Dev 3).
- Module4.Api             -> Core, Infrastructure, Payment, Shipping. Thin controllers.
- Module4.MockServices    : standalone (Dev 2, 3).
- Module4.Web             : MVC, calls the Api over HTTP (Dev 5, 6).
- Module4.Tests           -> Core, Infrastructure.
Namespace = folder path (e.g. Module4.Core.Contracts).
 
## 3. Working procedure (MANDATORY for every prompt)
1. Read this file. Read only the extra files the prompt lists under READ.
2. Create/edit only files listed under the prompt's FILES. Need another file ->
   STOP and report.
3. Do not guess. If something is ambiguous, use assumptions A1..A12 below; if still
   missing -> STOP and ask.
4. Run `dotnet build Module4.sln` and `dotnet test Module4.sln`. Fix until there are
   0 build errors and all tests pass. Never delete/skip/edit a test just to pass.
5. Add no NuGet packages beyond what the prompt allows. EF Core uses 8.0.*.
6. Work on the branch named in the prompt header (feature/dev<N>-<prompt id>).
   Commit message "P<id>: <module name>". Never push to main; ask Dev 1 to review and merge.
7. FINAL REPORT (exactly 5 items): (a) files created/changed; (b) commands run +
   results; (c) assumptions used; (d) unfinished work or risks; (e) questions a
   human must decide.
 
## 4. Code conventions
- Money: `decimal`, rounded with Money.Round (2 decimals, AwayFromZero). No double/float.
- Time: UTC. Use the injected `TimeProvider`; never call DateTime.Now / DateTime.UtcNow
  directly in services (unless a prompt says otherwise).
- Business errors: throw `DomainException(ErrorCode, message)`. Never throw a bare Exception.
- Everything async, accept a CancellationToken. No .Result / .Wait().
- English identifiers; short English comments that explain "why" only.
- One class per file. Keep files small (target < 150 lines). Clear names.
- No hard-coded configuration numbers: use CheckoutOptions (section "Checkout").
- Never commit real passwords/connection strings. Use user-secrets or environment variables.
- Never change `OrderTable.status` outside OrderStatusWriter (except the initial INSERT
  in checkout).
- DI registration: implement your own partial hook in Infrastructure/DependencyInjection.<Name>.cs.
  Never edit Infrastructure/DependencyInjection.cs after P5.
- Changes to Module4.Core (DTO, interface, enum) go through a PR reviewed by Dev 1; never change an
  existing member's signature without announcing it.
 
## 5. Order statuses (OrderTable.status, has a CHECK constraint)
PendingPayment, Paid, Confirmed, Shipping, Delivered, DeliveryFailed, Cancelled,
ReturnRequested, Refunded.
The C# enum names equal the strings stored in the DB (use ToString()/Enum.Parse).
 
## 6. Data (from the 2 SQL files)
- CheckoutSession(id, buyerId, addressId, paymentMethod 'PayPal'|'COD',
  shippingCouponId, shippingDiscount, depositAmount, totalPrice, createdAt)
- OrderTable(id, buyerId, addressId, orderDate, totalPrice, status, checkoutSessionId,
  sellerId, sourceType 'BuyNow'|'Auction', paymentMethod, subtotal, voucherId,
  discountAmount, totalWeightKg, shippingFee, shippingDiscount, depositAmount,
  paymentDeadline, cancelReason, updatedAt)
  totalPrice = subtotal - discountAmount + shippingFee - shippingDiscount
- OrderItem(id, orderId, productId, quantity, unitPrice)
- OrderStatusHistory(id, orderId, fromStatus, toStatus, changedBy, source, note, changedAt)
- Product(id, title, price, sellerId, isAuction, auctionClosed, weightKg, ...)
- Inventory(productId UNIQUE, quantity, lastUpdated) - 1 row per product
- Coupon(id, code UNIQUE, discountPercent, startDate, endDate, maxUsage, productId,
  type 'Seller'|'Shipping', sellerId, isActive)
- CouponUsage(id, couponId, userId, orderId, checkoutSessionId, usedAt, isReleased)
- Address(id, userId, fullName, phone, street, city, state, country, isDefault)
  The province used for shipping fees = Address.state.
- ShippingInfo(orderId UNIQUE, carrier, trackingNumber, status, ...) - Dev 3's.
 
## 7. Configuration (appsettings.json)
"Checkout": { "PaymentTimeoutMinutes": 1, "CodDepositPercent": 20, "MaxQuantityPerLine": 99 }
"ConnectionStrings": { "Default": "<set via user-secrets>" }
"Auth": { "AllowDebugHeaders": false }
 
## 8. Assumptions
A1  The Coupon table has no "minimum order / maximum discount", so these are not
    checked. maxUsage NULL or <= 0 means unlimited. Usage count = number of
    CouponUsage rows with isReleased = 0. A user may use the same coupon several
    times until maxUsage is reached.
A2  Vouchers are chosen by code. Each seller has at most 1 voucher per checkout.
    A voucher with a productId only discounts that product's line. Shipping coupon:
    1 per session, a % off the session's total shipping fee, split proportionally
    across the sub-orders.
A3  Login belongs to another module. The Api reads the user from the
    NameIdentifier claim; when Auth:AllowDebugHeaders=true it also accepts the
    headers X-Debug-UserId and X-Debug-Role (dev/demo only).
A4  User.role has the values Buyer / Seller / Admin (case-insensitive).
A5  Auction orders are pre-created by a job (Dev 4): sourceType='Auction',
    status='PendingPayment', buyerId = winner, with OrderItem rows (unitPrice =
    winning price), no addressId and no checkoutSessionId yet. Checking out an
    auction order covers exactly that one order (no mixing with a cart) and does
    not deduct stock.
A6  Payment timeout = 1 minute (Checkout:PaymentTimeoutMinutes). COD deposit = 20%
    (Checkout:CodDepositPercent), rounded per sub-order.
A7  Buy-now price = Product.price. Products with isAuction=1 cannot be bought now.
    A seller cannot buy their own product.
A8  The real shipping fee is Dev 3's job. Until then, use a fake (flat 5.00).
A9  Cancelling a paid order needs a refund: call IRefundService (Dev 2 builds it).
    Until then, use a fake that returns a 501 error.
A10 Money rounding: 2 decimals, MidpointRounding.AwayFromZero. All times are UTC.
A11 Order statuses and transition rules are exactly the table in P3.
A12 Order weight = sum of (Product.weightKg x quantity).

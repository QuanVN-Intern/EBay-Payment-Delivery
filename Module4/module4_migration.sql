/* =====================================================================
   CloneEbayDB - Module 4 (Payment & Shipping) migration
   Chay SAU clone_ebay_sqlserver_schema.sql. Script co the chay lai nhieu lan.

   Quy uoc:
   - CheckoutSession = 1 lan thanh toan cua buyer (co the gom nhieu seller)
   - OrderTable      = don con, 1 don cho moi seller (cot sellerId)
   - Don dau gia do job tao truoc (chua co addressId / checkoutSessionId),
     khi winner checkout thi gan vao 1 CheckoutSession.
   - Trang thai don (OrderTable.status):
       PendingPayment, Paid, Confirmed, Shipping, Delivered,
       DeliveryFailed, Cancelled, ReturnRequested, Refunded
   - Moi lan doi trang thai phai di qua OrderStateMachine va ghi OrderStatusHistory.
   ===================================================================== */
USE CloneEbayDB;
GO
SET NOCOUNT ON;
GO

/* ---------- 1. Product: can nang + dong phien dau gia ---------- */
IF COL_LENGTH('dbo.Product','weightKg') IS NULL
    ALTER TABLE dbo.Product ADD weightKg DECIMAL(8,2) NOT NULL
        CONSTRAINT DF_Product_weightKg DEFAULT 0;
IF COL_LENGTH('dbo.Product','auctionClosed') IS NULL
    ALTER TABLE dbo.Product ADD auctionClosed BIT NOT NULL
        CONSTRAINT DF_Product_auctionClosed DEFAULT 0;
IF COL_LENGTH('dbo.Product','auctionClosedAt') IS NULL
    ALTER TABLE dbo.Product ADD auctionClosedAt DATETIME NULL;
IF COL_LENGTH('dbo.Product','winningBidId') IS NULL
    ALTER TABLE dbo.Product ADD winningBidId INT NULL
        CONSTRAINT FK_Product_WinningBid FOREIGN KEY REFERENCES dbo.Bid(id);
GO

/* ---------- 2. Coupon: voucher cua seller / coupon van chuyen ---------- */
-- type = 'Seller'   : voucher cua 1 seller (sellerId bat buoc), ap len don con cua seller do.
--                     Neu productId co gia tri thi chi giam cho dong san pham do.
-- type = 'Shipping' : coupon van chuyen cua he thong (sellerId = NULL), 1 coupon / CheckoutSession.
IF COL_LENGTH('dbo.Coupon','type') IS NULL
    ALTER TABLE dbo.Coupon ADD [type] NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Coupon_type DEFAULT 'Seller';
IF COL_LENGTH('dbo.Coupon','sellerId') IS NULL
    ALTER TABLE dbo.Coupon ADD sellerId INT NULL
        CONSTRAINT FK_Coupon_Seller FOREIGN KEY REFERENCES dbo.[User](id);
IF COL_LENGTH('dbo.Coupon','isActive') IS NULL
    ALTER TABLE dbo.Coupon ADD isActive BIT NOT NULL
        CONSTRAINT DF_Coupon_isActive DEFAULT 1;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Coupon_type')
    ALTER TABLE dbo.Coupon ADD CONSTRAINT CK_Coupon_type
        CHECK ([type] IN ('Seller','Shipping'));
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Coupon_code' AND object_id = OBJECT_ID('dbo.Coupon'))
    CREATE UNIQUE INDEX UX_Coupon_code ON dbo.Coupon(code) WHERE code IS NOT NULL;
GO

/* ---------- 3. CheckoutSession (don cha) ---------- */
IF OBJECT_ID('dbo.CheckoutSession','U') IS NULL
CREATE TABLE dbo.CheckoutSession (
    id               INT IDENTITY(1,1) PRIMARY KEY,
    buyerId          INT NOT NULL FOREIGN KEY REFERENCES dbo.[User](id),
    addressId        INT NOT NULL FOREIGN KEY REFERENCES dbo.[Address](id),
    paymentMethod    NVARCHAR(20) NOT NULL,                 -- 'PayPal' | 'COD'
    shippingCouponId INT NULL FOREIGN KEY REFERENCES dbo.Coupon(id),
    shippingDiscount DECIMAL(10,2) NOT NULL DEFAULT 0,      -- tong giam phi ship (da chia cho cac don con)
    depositAmount    DECIMAL(10,2) NOT NULL DEFAULT 0,      -- tong coc COD
    totalPrice       DECIMAL(10,2) NOT NULL DEFAULT 0,      -- tong tien phai tra cua ca session
    createdAt        DATETIME NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT CK_CheckoutSession_method CHECK (paymentMethod IN ('PayPal','COD'))
);
GO

/* ---------- 4. OrderTable: don con theo seller ---------- */
IF COL_LENGTH('dbo.OrderTable','checkoutSessionId') IS NULL
    ALTER TABLE dbo.OrderTable ADD checkoutSessionId INT NULL
        CONSTRAINT FK_Order_Session FOREIGN KEY REFERENCES dbo.CheckoutSession(id);
IF COL_LENGTH('dbo.OrderTable','sellerId') IS NULL
    ALTER TABLE dbo.OrderTable ADD sellerId INT NULL
        CONSTRAINT FK_Order_Seller FOREIGN KEY REFERENCES dbo.[User](id);
IF COL_LENGTH('dbo.OrderTable','sourceType') IS NULL
    ALTER TABLE dbo.OrderTable ADD sourceType NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Order_sourceType DEFAULT 'BuyNow';          -- 'BuyNow' | 'Auction'
IF COL_LENGTH('dbo.OrderTable','paymentMethod') IS NULL
    ALTER TABLE dbo.OrderTable ADD paymentMethod NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.OrderTable','subtotal') IS NULL
    ALTER TABLE dbo.OrderTable ADD subtotal DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Order_subtotal DEFAULT 0;
IF COL_LENGTH('dbo.OrderTable','voucherId') IS NULL
    ALTER TABLE dbo.OrderTable ADD voucherId INT NULL
        CONSTRAINT FK_Order_Voucher FOREIGN KEY REFERENCES dbo.Coupon(id);
IF COL_LENGTH('dbo.OrderTable','discountAmount') IS NULL
    ALTER TABLE dbo.OrderTable ADD discountAmount DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Order_discount DEFAULT 0;
IF COL_LENGTH('dbo.OrderTable','totalWeightKg') IS NULL
    ALTER TABLE dbo.OrderTable ADD totalWeightKg DECIMAL(8,2) NOT NULL
        CONSTRAINT DF_Order_weight DEFAULT 0;
IF COL_LENGTH('dbo.OrderTable','shippingFee') IS NULL
    ALTER TABLE dbo.OrderTable ADD shippingFee DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Order_shippingFee DEFAULT 0;
IF COL_LENGTH('dbo.OrderTable','shippingDiscount') IS NULL
    ALTER TABLE dbo.OrderTable ADD shippingDiscount DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Order_shippingDiscount DEFAULT 0;
IF COL_LENGTH('dbo.OrderTable','depositAmount') IS NULL
    ALTER TABLE dbo.OrderTable ADD depositAmount DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Order_deposit DEFAULT 0;
IF COL_LENGTH('dbo.OrderTable','paymentDeadline') IS NULL
    ALTER TABLE dbo.OrderTable ADD paymentDeadline DATETIME NULL;
IF COL_LENGTH('dbo.OrderTable','cancelReason') IS NULL
    ALTER TABLE dbo.OrderTable ADD cancelReason NVARCHAR(200) NULL;
IF COL_LENGTH('dbo.OrderTable','updatedAt') IS NULL
    ALTER TABLE dbo.OrderTable ADD updatedAt DATETIME NOT NULL
        CONSTRAINT DF_Order_updatedAt DEFAULT GETUTCDATE();
GO
-- totalPrice = subtotal - discountAmount + shippingFee - shippingDiscount
-- Neu da co du lieu cu voi status khac danh sach nay, UPDATE chuan hoa truoc khi chay.
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Order_status')
    ALTER TABLE dbo.OrderTable ADD CONSTRAINT CK_Order_status CHECK (status IN
        ('PendingPayment','Paid','Confirmed','Shipping','Delivered',
         'DeliveryFailed','Cancelled','ReturnRequested','Refunded'));
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Order_source')
    ALTER TABLE dbo.OrderTable ADD CONSTRAINT CK_Order_source
        CHECK (sourceType IN ('BuyNow','Auction'));
-- Index cho job huy don: quet don PendingPayment da qua han
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Order_PendingDeadline' AND object_id = OBJECT_ID('dbo.OrderTable'))
    CREATE INDEX IX_Order_PendingDeadline ON dbo.OrderTable(paymentDeadline)
        WHERE status = 'PendingPayment';
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Order_Buyer' AND object_id = OBJECT_ID('dbo.OrderTable'))
    CREATE INDEX IX_Order_Buyer ON dbo.OrderTable(buyerId, orderDate DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Order_Seller' AND object_id = OBJECT_ID('dbo.OrderTable'))
    CREATE INDEX IX_Order_Seller ON dbo.OrderTable(sellerId, status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Order_Session' AND object_id = OBJECT_ID('dbo.OrderTable'))
    CREATE INDEX IX_Order_Session ON dbo.OrderTable(checkoutSessionId);
GO

/* ---------- 5. OrderStatusHistory: nhat ky may trang thai ---------- */
IF OBJECT_ID('dbo.OrderStatusHistory','U') IS NULL
CREATE TABLE dbo.OrderStatusHistory (
    id         INT IDENTITY(1,1) PRIMARY KEY,
    orderId    INT NOT NULL FOREIGN KEY REFERENCES dbo.OrderTable(id),
    fromStatus NVARCHAR(20) NULL,
    toStatus   NVARCHAR(20) NOT NULL,
    changedBy  INT NULL FOREIGN KEY REFERENCES dbo.[User](id),   -- NULL neu do he thong
    source     NVARCHAR(30) NOT NULL,       -- Buyer | Seller | Admin | ShippingApi | CancelJob | AuctionJob
    note       NVARCHAR(500) NULL,
    changedAt  DATETIME NOT NULL DEFAULT GETUTCDATE()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_OrderStatusHistory_Order' AND object_id = OBJECT_ID('dbo.OrderStatusHistory'))
    CREATE INDEX IX_OrderStatusHistory_Order ON dbo.OrderStatusHistory(orderId, changedAt);
GO

/* ---------- 6. Payment ---------- */
-- type: Full | Deposit | CodCollection | Refund
--   Full/Deposit    -> gan checkoutSessionId (thanh toan 1 lan cho ca session)
--   CodCollection / Refund -> gan orderId (theo tung don con)
-- status: Pending | Success | Failed
IF COL_LENGTH('dbo.Payment','transactionId') IS NULL
    ALTER TABLE dbo.Payment ADD transactionId NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Payment','provider') IS NULL
    ALTER TABLE dbo.Payment ADD provider NVARCHAR(30) NULL;               -- PayPalMock | Cod
IF COL_LENGTH('dbo.Payment','type') IS NULL
    ALTER TABLE dbo.Payment ADD [type] NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Payment_type DEFAULT 'Full';
IF COL_LENGTH('dbo.Payment','checkoutSessionId') IS NULL
    ALTER TABLE dbo.Payment ADD checkoutSessionId INT NULL
        CONSTRAINT FK_Payment_Session FOREIGN KEY REFERENCES dbo.CheckoutSession(id);
IF COL_LENGTH('dbo.Payment','failureReason') IS NULL
    ALTER TABLE dbo.Payment ADD failureReason NVARCHAR(500) NULL;
IF COL_LENGTH('dbo.Payment','createdAt') IS NULL
    ALTER TABLE dbo.Payment ADD createdAt DATETIME NOT NULL
        CONSTRAINT DF_Payment_createdAt DEFAULT GETUTCDATE();
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Payment_type')
    ALTER TABLE dbo.Payment ADD CONSTRAINT CK_Payment_type
        CHECK ([type] IN ('Full','Deposit','CodCollection','Refund'));
-- transactionId la khoa chong xu ly trung (idempotency)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Payment_transactionId' AND object_id = OBJECT_ID('dbo.Payment'))
    CREATE UNIQUE INDEX UX_Payment_transactionId ON dbo.Payment(transactionId) WHERE transactionId IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Payment_Order' AND object_id = OBJECT_ID('dbo.Payment'))
    CREATE INDEX IX_Payment_Order ON dbo.Payment(orderId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Payment_Session' AND object_id = OBJECT_ID('dbo.Payment'))
    CREATE INDEX IX_Payment_Session ON dbo.Payment(checkoutSessionId);
GO

/* ---------- 7. ShippingZone + ShippingInfo ---------- */
IF OBJECT_ID('dbo.ShippingZone','U') IS NULL
CREATE TABLE dbo.ShippingZone (
    id                  INT IDENTITY(1,1) PRIMARY KEY,
    province            NVARCHAR(50) NOT NULL UNIQUE,   -- khop Address.state; 'DEFAULT' la muc du phong
    baseFee             DECIMAL(10,2) NOT NULL,
    overweightSurcharge DECIMAL(10,2) NOT NULL DEFAULT 0,
    weightThresholdKg   DECIMAL(8,2) NOT NULL DEFAULT 10,
    estimatedDays       INT NOT NULL DEFAULT 3,
    isActive            BIT NOT NULL DEFAULT 1
);
GO
-- Du lieu mau (gia tri chi de demo, nhom tu dieu chinh)
IF NOT EXISTS (SELECT 1 FROM dbo.ShippingZone WHERE province = N'DEFAULT')
    INSERT INTO dbo.ShippingZone (province, baseFee, overweightSurcharge, estimatedDays) VALUES
        (N'DEFAULT',           5.00, 3.00, 5),
        (N'Hà Nội',            2.00, 2.00, 2),
        (N'Hồ Chí Minh',       3.00, 2.00, 2),
        (N'Đà Nẵng',           3.50, 2.50, 3);
GO

IF COL_LENGTH('dbo.ShippingInfo','sellerId') IS NULL
    ALTER TABLE dbo.ShippingInfo ADD sellerId INT NULL
        CONSTRAINT FK_Shipping_Seller FOREIGN KEY REFERENCES dbo.[User](id);
IF COL_LENGTH('dbo.ShippingInfo','retryCount') IS NULL
    ALTER TABLE dbo.ShippingInfo ADD retryCount INT NOT NULL
        CONSTRAINT DF_Shipping_retry DEFAULT 0;
IF COL_LENGTH('dbo.ShippingInfo','failureReason') IS NULL
    ALTER TABLE dbo.ShippingInfo ADD failureReason NVARCHAR(500) NULL;
IF COL_LENGTH('dbo.ShippingInfo','deliveredAt') IS NULL
    ALTER TABLE dbo.ShippingInfo ADD deliveredAt DATETIME NULL;
IF COL_LENGTH('dbo.ShippingInfo','lastUpdated') IS NULL
    ALTER TABLE dbo.ShippingInfo ADD lastUpdated DATETIME NOT NULL
        CONSTRAINT DF_Shipping_updated DEFAULT GETUTCDATE();
GO
-- Moi don con co dung 1 van don
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Shipping_Order' AND object_id = OBJECT_ID('dbo.ShippingInfo'))
    CREATE UNIQUE INDEX UX_Shipping_Order ON dbo.ShippingInfo(orderId) WHERE orderId IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Shipping_Tracking' AND object_id = OBJECT_ID('dbo.ShippingInfo'))
    CREATE UNIQUE INDEX UX_Shipping_Tracking ON dbo.ShippingInfo(trackingNumber) WHERE trackingNumber IS NOT NULL;
GO

/* ---------- 8. CouponUsage ---------- */
IF OBJECT_ID('dbo.CouponUsage','U') IS NULL
CREATE TABLE dbo.CouponUsage (
    id                INT IDENTITY(1,1) PRIMARY KEY,
    couponId          INT NOT NULL FOREIGN KEY REFERENCES dbo.Coupon(id),
    userId            INT NOT NULL FOREIGN KEY REFERENCES dbo.[User](id),
    orderId           INT NULL FOREIGN KEY REFERENCES dbo.OrderTable(id),            -- voucher seller
    checkoutSessionId INT NULL FOREIGN KEY REFERENCES dbo.CheckoutSession(id),       -- coupon van chuyen
    usedAt            DATETIME NOT NULL DEFAULT GETUTCDATE(),
    isReleased        BIT NOT NULL DEFAULT 0      -- 1 khi don bi huy, tra lai luot dung
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CouponUsage_Coupon' AND object_id = OBJECT_ID('dbo.CouponUsage'))
    CREATE INDEX IX_CouponUsage_Coupon ON dbo.CouponUsage(couponId, isReleased);
GO

/* ---------- 9. Inventory: 1 dong / san pham ---------- */
-- Tru ton kho nguyen tu trong 1 cau lenh de tranh ban lo:
--   UPDATE dbo.Inventory SET quantity = quantity - @qty, lastUpdated = GETUTCDATE()
--   WHERE productId = @pid AND quantity >= @qty;   -- @@ROWCOUNT = 0 => het hang
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Inventory_Product' AND object_id = OBJECT_ID('dbo.Inventory'))
    CREATE UNIQUE INDEX UX_Inventory_Product ON dbo.Inventory(productId) WHERE productId IS NOT NULL;
GO

/* ---------- 10. Notification (dung chung ca he thong) ---------- */
IF OBJECT_ID('dbo.Notification','U') IS NULL
CREATE TABLE dbo.Notification (
    id        INT IDENTITY(1,1) PRIMARY KEY,
    userId    INT NOT NULL FOREIGN KEY REFERENCES dbo.[User](id),
    type      NVARCHAR(30) NOT NULL,          -- Order | Payment | Shipping | Promotion | System
    title     NVARCHAR(200) NOT NULL,
    content   NVARCHAR(MAX) NULL,
    orderId   INT NULL FOREIGN KEY REFERENCES dbo.OrderTable(id),
    isRead    BIT NOT NULL DEFAULT 0,
    createdAt DATETIME NOT NULL DEFAULT GETUTCDATE()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notification_User' AND object_id = OBJECT_ID('dbo.Notification'))
    CREATE INDEX IX_Notification_User ON dbo.Notification(userId, isRead, createdAt DESC);
GO

/* ---------- 11. EmailLog ---------- */
IF OBJECT_ID('dbo.EmailLog','U') IS NULL
CREATE TABLE dbo.EmailLog (
    id           INT IDENTITY(1,1) PRIMARY KEY,
    toEmail      NVARCHAR(100) NOT NULL,
    subject      NVARCHAR(200) NOT NULL,
    templateName NVARCHAR(50) NULL,
    orderId      INT NULL FOREIGN KEY REFERENCES dbo.OrderTable(id),
    status       NVARCHAR(20) NOT NULL DEFAULT 'Pending',     -- Pending | Sent | Failed
    errorMessage NVARCHAR(MAX) NULL,
    retryCount   INT NOT NULL DEFAULT 0,
    createdAt    DATETIME NOT NULL DEFAULT GETUTCDATE(),
    sentAt       DATETIME NULL
);
GO

/* ---------- 12. TransactionLog: log giao tiep giua cac module ---------- */
-- Du lieu nhay cam (payload thanh toan) luu ma hoa o tang ung dung vao sensitivePayload.
IF OBJECT_ID('dbo.TransactionLog','U') IS NULL
CREATE TABLE dbo.TransactionLog (
    id                INT IDENTITY(1,1) PRIMARY KEY,
    transactionId     NVARCHAR(100) NULL,
    correlationId     UNIQUEIDENTIFIER NULL,          -- xuyen suot 1 request qua nhieu module
    sourceModule      NVARCHAR(50) NOT NULL,          -- Api | Payment | Shipping | Notification | Job
    targetModule      NVARCHAR(50) NULL,
    operation         NVARCHAR(100) NOT NULL,         -- vi du: PayPal.Capture, Carrier.CreateShipment
    orderId           INT NULL FOREIGN KEY REFERENCES dbo.OrderTable(id),
    checkoutSessionId INT NULL FOREIGN KEY REFERENCES dbo.CheckoutSession(id),
    isSuccess         BIT NOT NULL,
    httpStatus        INT NULL,
    durationMs        INT NULL,
    errorMessage      NVARCHAR(MAX) NULL,
    sensitivePayload  VARBINARY(MAX) NULL,
    createdAt         DATETIME NOT NULL DEFAULT GETUTCDATE()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TransactionLog_Txn' AND object_id = OBJECT_ID('dbo.TransactionLog'))
    CREATE INDEX IX_TransactionLog_Txn ON dbo.TransactionLog(transactionId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TransactionLog_Order' AND object_id = OBJECT_ID('dbo.TransactionLog'))
    CREATE INDEX IX_TransactionLog_Order ON dbo.TransactionLog(orderId, createdAt);
GO

PRINT 'Module 4 migration hoan tat.';
GO

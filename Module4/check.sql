SET NOCOUNT ON;
SELECT COUNT(*) AS so_bang_ky_vong_24 FROM sys.tables;
SELECT 'THIEU BANG' AS loai, v.n AS ten
FROM (VALUES ('CheckoutSession'),('OrderStatusHistory'),('ShippingZone'),('CouponUsage'),('Notification'),('EmailLog'),('TransactionLog')) v(n)
WHERE OBJECT_ID('dbo.' + v.n) IS NULL
UNION ALL
SELECT 'THIEU COT', t.tbl + '.' + s.value
FROM (VALUES
 ('Product','weightKg,auctionClosed,auctionClosedAt,winningBidId'),
 ('Coupon','type,sellerId,isActive'),
 ('OrderTable','checkoutSessionId,sellerId,sourceType,paymentMethod,subtotal,voucherId,discountAmount,totalWeightKg,shippingFee,shippingDiscount,depositAmount,paymentDeadline,cancelReason,updatedAt'),
 ('Payment','transactionId,provider,type,checkoutSessionId,failureReason,createdAt'),
 ('ShippingInfo','sellerId,retryCount,failureReason,deliveredAt,lastUpdated')) t(tbl, cols)
CROSS APPLY STRING_SPLIT(t.cols, ',') s
WHERE COL_LENGTH('dbo.' + t.tbl, s.value) IS NULL
UNION ALL
SELECT 'THIEU RANG BUOC/INDEX', v.n
FROM (VALUES ('CK_Coupon_type'),('CK_Order_status'),('CK_Order_source'),('CK_Payment_type'),('CK_CheckoutSession_method'),
 ('UX_Coupon_code'),('IX_Order_PendingDeadline'),('UX_Payment_transactionId'),('UX_Shipping_Order'),('UX_Shipping_Tracking'),('UX_Inventory_Product')) v(n)
WHERE NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = v.n)
  AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = v.n);
SELECT COUNT(*) AS shippingzone_ky_vong_4 FROM dbo.ShippingZone;
SELECT COUNT(*) AS shippingzone_loi_font_ky_vong_0 FROM dbo.ShippingZone WHERE province LIKE '%?%';

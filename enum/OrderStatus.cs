namespace RIS
{
    public enum OrderStatus
    {
        // unconfirmed order                                    [all]
        Unconfirmed,
        // kitchen received order and start preparing           [all]
        Preparing,
        // ready to serve                                       [all]
        Ready,
        // served                                               [dine in]
        Served,
        // rider is deliverying order                           [delivery]
        OnTheWay,
        // order delivered                                      [delivery]
        Delivered,
        // order completed                                      [dine in, takeaway]
        Completed,
        // order cancelled                                      [all]
        Cancelled
    }
}
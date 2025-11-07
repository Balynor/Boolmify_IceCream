    using AutoMapper;
    using Boolmify.Dtos;
    using Boolmify.Dtos.Account;
    using Boolmify.Dtos.AddOn;
    using Boolmify.Dtos.BannerDto;
    using Boolmify.Dtos.Cart;
    using Boolmify.Dtos.Category;
    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Dtos.Coupon;
    using Boolmify.Dtos.Delivery;
    using Boolmify.Dtos.FAQ;
    using Boolmify.Dtos.Favorite;
    using Boolmify.Dtos.Occasion;
    using Boolmify.Dtos.Order;
    using Boolmify.Dtos.Payment;
    using Boolmify.Dtos.Product;
    using Boolmify.Dtos.Review;
    using Boolmify.Dtos.Ticket;
    using Boolmify.Models;
    using Boolmify.Models.Wallet;

    namespace Boolmify.Mapping;

    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            //Notification
            CreateMap<Notification, NotificationDto>()
                .ForMember(d => d.Type, opt => opt.MapFrom(s => s.Type.ToString()));

            // ✅ Wallet mapping
            CreateMap<Wallet, WalletDto>()
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Balance))
                .ForMember(dest => dest.Transactions, opt => opt.MapFrom(src => src.Transactions));

            CreateMap<WalletTransaction, WalletTransactionDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

            
            // addonproduct
            CreateMap<ProductAddOn, ProductAddOnDto>().ReverseMap();
            CreateMap<CreateProductAddOnDto, ProductAddOn>();
            CreateMap<UpdateProductAddOnDto, ProductAddOn>();
              // Account / User
            CreateMap<AppUser, UserDto>().ReverseMap();
            CreateMap<CreateUserDto, AppUser>();
            CreateMap<UpdateUserDto, AppUser>();

            // Product
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();
            
            // Product → ProductListItemDto (برای Landing)
            CreateMap<Product, ProductListItemDto>()
                .ForMember(dest => dest.Arrangement, opt => opt.MapFrom(src => src.ArrangementType.ToString()))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => 
                    src.Images.FirstOrDefault() != null ? src.Images.First().ImageUrl : null
                ));
            
            //productImage
            CreateMap<ProductImage, ProductImageDto>().ReverseMap();
            CreateMap<CreateProductImageDto, ProductImage>();
            CreateMap<UpdateProductImageDto, ProductImage>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            // Category
            // Entity -> CategoryDto
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children));

            // Entity -> CategoryTreeDto
            CreateMap<Category, CategoryTreeDto>()
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children));
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            // --- Cart Mapping ---
            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id))
                .ReverseMap();

            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.Quantity * src.Product.Price));

            CreateMap<AddToCartDto, CartItem>();
            CreateMap<UpdateCartItemDto, CartItem>();


            // Order
            CreateMap<Order, OrderDto>();
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.AddOns, opt => opt.MapFrom(src => src.OrderItemsAddOns));
            CreateMap<OrderItemAddOn, OrderItemAddOnDto>();
            CreateMap<CreateOrderDto, Order>();

            CreateMap<UpdateOrderDto, Order>();

            // Coupon
            CreateMap<Coupon, CouponDto>()
                .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.DiscountType.ToString()))
                .ReverseMap();

            CreateMap<CreateCouponDto, Coupon>();
            CreateMap<UpdateCouponDto, Coupon>();

            // Review
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName));
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();
            // Review → ReviewDto
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName));

            // CreateReviewDto → Review
            CreateMap<CreateReviewDto, Review>();

            // UpdateReviewDto → Review
            CreateMap<UpdateReviewDto, Review>()
                .ForMember(dest => dest.ReviewId, opt => opt.Ignore());

            // Comment → CommentDto
            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            // CreateCommentDto → Comment
            CreateMap<CreateCommentDto, Comment>();

            // UpdateCommentDto → Comment
            CreateMap<UpdateCommentDto, Comment>()
                .ForMember(dest => dest.CommentId, opt => opt.Ignore()) // کلید رو تغییر نده
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content));
            // Ticket
            CreateMap<Ticket, TicketDto>().ReverseMap();
            CreateMap<TicketMessage, TicketMessageDto>().ReverseMap();
            CreateMap<CreateTicketDto, Ticket>();
            CreateMap<CreateTicketMessageDto, TicketMessage>();
            CreateMap<UpdateTicketStatusDto, Ticket>();

            // Banner
            CreateMap<Banner, BannerDto>().ReverseMap();
            CreateMap<CreateBannerDto, Banner>();
            CreateMap<UpdateBannerDto, Banner>();

            // Delivery
            CreateMap<Delivery, DeliveryDto>().ReverseMap();
            CreateMap<AssignDeliveryDto, Delivery>();

            // FAQ
            CreateMap<FAQ, FAQDto>().ReverseMap();
            CreateMap<CreateFAQDto, FAQ>();
            CreateMap<UpdateFAQDto, FAQ>();

            // Occasion
            CreateMap<Occasion, OccasionDto>().ReverseMap();
            CreateMap<CreateOccasionDto, Occasion>();
            CreateMap<UpdateOccasionDto, Occasion>();

            // Payment → PaymentDto
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.PaidAt, opt => opt.MapFrom(src => src.PaidAt))
                .ForMember(dest => dest.GatewayMessage, opt => opt.MapFrom(src => src.GatewayMessage));

            // CreatePaymentDto → Payment
            CreateMap<CreatePaymentDto, Payment>();

            // UpdatePaymentStatusDto → Payment
            CreateMap<UpdatePaymentStatusDto, Payment>()
                .ForMember(dest => dest.Status, opt
                    => opt.MapFrom(src => Enum.Parse<PaymentStatus>(src.Status, true)));
            
           
            
            // Favorite
            CreateMap<Favorite, FavoriteDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src =>
                    src.Product.Images.Select(i => i.ImageUrl).ToList()
                ));
            
            //Notification
            CreateMap<Notification, NotificationDto>()
                .ForMember(d => d.Type, opt => opt.MapFrom(s => s.Type.ToString()));


        }
    }
    
    
    
    
(function ($) {
    "use strict";

    // Khởi tạo WOW.js (Hiệu ứng khi cuộn trang)
    new WOW().init();


    // Khởi tạo Carousel cho Đánh giá (Testimonials)
    $('.testimonial-carousel').owlCarousel({
        autoplay: true,
        smartSpeed: 1000, // Tốc độ 1 giây là mượt cho việc mờ/hiện
        loop: true,
        nav: false,
        dots: true,
        items: 1,
        dotsData: false, // Đã sửa ở bước trước
    });


    $('.product-carousel').owlCarousel({
        autoplay: true,
        autoplayTimeout: 5000, // Thêm: Tự động trượt sau 5 giây

        // Tốc độ chuyển slide
        smartSpeed: 700,

        // Dừng chạy khi rê chuột vào 
        autoplayHoverPause: true,

        loop: false, // Giữ nguyên: Không lặp lại
        nav: true, // Bật nút Next/Prev
        dots: false, // Tắt dấu chấm
        margin: 25, // Khoảng cách giữa các sản phẩm
        navText: [ // Tùy chỉnh nút Next/Prev
            '<i class="bi bi-chevron-left"></i>',
            '<i class="bi bi-chevron-right"></i>'
        ],
        responsive: {
            0: {
                items: 1 // 1 sản phẩm trên mobile
            },
            768: {
                items: 2 // 2 sản phẩm trên tablet
            },
            992: {
                items: 3 // 3 sản phẩm trên desktop
            },
            1200: {
                items: 4 // 4 sản phẩm trên desktop lớn
            }
        }
    });
    // ================================================


    // NÚT "BACK TO TOP"
    $(window).scroll(function () {
        if ($(this).scrollTop() > 300) {
            $('.back-to-top').fadeIn('slow');
        } else {
            $('.back-to-top').fadeOut('slow');
        }
    });

    $('.back-to-top').click(function () {
        $('html, body').animate({ scrollTop: 0 }, 1000, 'easeInOutExpo');
        return false;
    });

})(jQuery);
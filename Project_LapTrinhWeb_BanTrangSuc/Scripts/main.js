(function ($) {
    "use strict";

    // Khởi tạo WOW.js (Hiệu ứng khi cuộn trang)
    new WOW().init();

    // Khởi tạo Carousel cho Đánh giá (Testimonials)
    // Code này lấy từ template, đảm bảo nó hoạt động
    $('.testimonial-carousel').owlCarousel({
        autoplay: true,
        smartSpeed: 1000,
        loop: true,
        nav: false, // Tắt nút Next/Prev của OwlCarousel
        dots: true, // Bật dấu chấm (dots)
        items: 1, // Luôn chỉ hiển thị 1 đánh giá
        dotsData: false,
    });

    // Khởi tạo Carousel cho Sản phẩm Bán chạy
    $('.product-carousel').owlCarousel({
        autoplay: true,
        smartSpeed: 1000,
        loop: false, // Không lặp lại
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

    //NÚT "BACK TO TOP"
    $(window).scroll(function () {
        if ($(this).scrollTop() > 300) { // Hiển thị sau khi cuộn 300px
            $('.back-to-top').fadeIn('slow');
        } else {
            $('.back-to-top').fadeOut('slow');
        }
    });

    $('.back-to-top').click(function () {
        // Tăng thời gian lên 1000ms (1 giây) cho mượt
        $('html, body').animate({ scrollTop: 0 }, 1000, 'easeInOutExpo');
        return false;
    });

})(jQuery);


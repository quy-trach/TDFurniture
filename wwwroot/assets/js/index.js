
$.fn.keyEnter = function (fn) {
    $(this).keypress(function (event) {
        var code = event.keyCode ? event.keyCode : event.which;
        if (code == 13) {
            fn($(this));
            return false;
        }
    });
};
$.fn.keyTab = function (fn) {
    $(this).keypress(function (event) {
        var code = event.keyCode ? event.keyCode : event.which;
        if (code == 9) {
            fn($(this));
            return false;
        }
    });
};
$.fn.keyEsc = function (fn) {
    $(this).keypress(function (event) {
        var code = event.keyCode ? event.keyCode : event.which;
        if (code == 27) {
            fn($(this));
            return false;
        }
    });
};

$(document).ready(function ($) {
    $('.home-slider').slick({
        lazyLoad: 'ondemand',
        autoplay: true,
        autoplaySpeed: 4000,
        fade: true,
        cssEase: 'linear',
        dots: true,
        arrows: false,
        infinite: true
    });

    if ($(".owl-blog").length > 0) {
        var itemCount = $(".owl-blog").children().length;
        $('.owl-blog').slick({
            arrows: true,
            dots: true,
            infinite: false,
            speed: 300,
            slidesToShow: 5,
            slidesToScroll: 5,
            rows: Math.floor(itemCount / 5),
            responsive: [
                {
                    breakpoint: 1024,
                    settings: {
                        arrows: true,
                        dots: true,
                        slidesToShow: 5,
                        slidesToScroll: 5,
                        rows: Math.floor(itemCount / 5),
                    }
                },
                {
                    breakpoint: 991,
                    settings: {
                        arrows: false,
                        dots: true,
                        slidesToShow: 3,
                        slidesToScroll: 3,
                        rows: Math.floor(itemCount / 3),
                    }
                },
                {
                    breakpoint: 767,
                    settings: {
                        arrows: false,
                        dots: true,
                        slidesToShow: 3,
                        slidesToScroll: 3,
                        rows: Math.floor(itemCount / 3),
                    }
                },
                {
                    breakpoint: 480,
                    settings: {
                        arrows: false,
                        dots: true,
                        slidesToShow: 2,
                        slidesToScroll: 2,
                        rows: Math.floor(itemCount / 2),
                    }
                }
            ]
        });
    }
    $('.brand-slick').slick({
        dots: false,
        infinite: false,
        speed: 300,
        slidesToShow: 11,
        slidesToScroll: 11,
        responsive: [
            {
                breakpoint: 1024,
                settings: {
                    slidesToShow: 11,
                    slidesToScroll: 11
                }
            },
            {
                breakpoint: 991,
                settings: {
                    slidesToShow: 5,
                    slidesToScroll: 5
                }
            },
            {
                breakpoint: 767,
                settings: {
                    slidesToShow: 5,
                    slidesToScroll: 5
                }
            },
            {
                breakpoint: 480,
                settings: {
                    slidesToShow: 3,
                    slidesToScroll: 3
                }
            }
        ]
    });

    if ($(".slick-home-new").length > 0) {
        var itemCount = $(".slick-home-new").children().length;
        $('.slick-home-new').slick({
            arrows: true,
            dots: true,
            infinite: true,
            speed: 300,
            slidesToShow: 5,
            slidesToScroll: 5,
            rows: Math.floor(itemCount / 5),
            responsive: [
                {
                    breakpoint: 1024,
                    settings: {
                        arrows: true,
                        dots: true,
                        slidesToShow: 5,
                        slidesToScroll: 5,
                        rows: Math.floor(itemCount / 5),
                    }
                },
                {
                    breakpoint: 991,
                    settings: {
                        arrows: false,
                        dots: true,
                        slidesToShow: 3,
                        slidesToScroll: 3,
                        rows: Math.floor(itemCount / 3),
                    }
                },
                {
                    breakpoint: 767,
                    settings: {
                        arrows: false,
                        dots: true,
                        slidesToShow: 2,
                        slidesToScroll: 2,
                        rows: Math.floor(itemCount / 2),
                    }
                },
                {
                    breakpoint: 480,
                    settings: {
                        arrows: false,
                        dots: true,
                        slidesToShow: 2,
                        slidesToScroll: 2,
                        rows: Math.floor(itemCount / 2),
                    }
                }
            ]
        });
    }

    $('.slick-home-product').slick({
        rows: 1,
        dots: true,
        infinite: true,
        speed: 300,
        slidesToShow: 4,
        slidesToScroll: 4,
        responsive: [
            {
                breakpoint: 1024,
                settings: {
                    slidesToShow: 4,
                    slidesToScroll: 4
                }
            },
            {
                breakpoint: 991,
                settings: {
                    slidesToShow: 3,
                    slidesToScroll: 3
                }
            },
            {
                breakpoint: 767,
                settings: {
                    slidesToShow: 2,
                    slidesToScroll: 2,
                    dots: true
                }
            },
            {
                breakpoint: 480,
                settings: {
                    slidesToShow: 2,
                    slidesToScroll: 2,
                    dots: true
                }
            }
        ]
    });

    $('.three-col-slick').slick({
        rows: 3,
        dots: true,
        arrows: true,
        infinite: true,
        speed: 300,
        slidesToShow: 1,
        slidesToScroll: 1,
        responsive: [
            {
                breakpoint: 1024,
                settings: {
                    slidesToShow: 1,
                    slidesToScroll: 1
                }
            },
            {
                breakpoint: 991,
                settings: {
                    slidesToShow: 2,
                    slidesToScroll: 2
                }
            },
            {
                breakpoint: 767,
                settings: {
                    slidesToShow: 2,
                    slidesToScroll: 2
                }
            },
            {
                breakpoint: 480,
                settings: {
                    slidesToShow: 1,
                    slidesToScroll: 1
                }
            }
        ]
    });
    $(".not-dqtab").each(function (e) {
        var $this1 = $(this);
        var datasection = $this1.closest('.not-dqtab').attr('data-section');
        $this1.find('.tabs-title li:first-child').addClass('current');
        var view = $this1.closest('.not-dqtab').attr('data-view');
        $this1.find('.tab-content').first().addClass('current');

        var _this = $(this).find('.content .button_show_tab');
        var droptab = $(this).find('.tab-desktop');

        $(_this).click(function () {
            if ($(droptab).hasClass('open')) {
                $(droptab).addClass('close').removeClass('open');
            } else {
                $(droptab).addClass('open').removeClass('close');
            }
        });
        $this1.find('.tabs-title.ajax li').click(function () {
            $(droptab).addClass('close').removeClass('open');
            var $this2 = $(this),
                tab_id = $this2.attr('data-tab'),
                url = $this2.attr('data-url');
            var etabs = $this2.closest('.e-tabs');
            etabs.find('.tab-viewall').attr('href', url);
            etabs.find('.tabs-title li').removeClass('current');
            etabs.find('.tab-content').removeClass('current');
            $this2.addClass('current');
            etabs.find("." + tab_id).addClass('current');
            if (!$this2.hasClass('has-content')) {
                $this2.addClass('has-content');
                getContentTab(url, "." + datasection + " ." + tab_id, view);
            }
        });
    });
    $('.not-dqtab .next').click(function (e) {
        var count = 0
        $(this).parents('.content').find('.tab-content').each(function (e) {
            count += 1;
        })
        var str = $(this).parent().find('.tab-titlexs').attr('data-tab'),
            res = str.replace("tab-", ""),
            datasection = $(this).closest('.not-dqtab').attr('data-section');
        res = Number(res);
        if (res < count) {
            var current = res + 1;
        } else {
            var current = 1;
        }
        action(current, datasection);
    })
    $('.not-dqtab .prev').click(function (e) {
        var count = 0
        $(this).parents('.content').find('.tab-content').each(function (e) {
            count += 1;
        })
        var str = $(this).parent().find('.tab-titlexs').attr('data-tab'),
            res = str.replace("tab-", ""),
            datasection = $(this).closest('.not-dqtab').attr('data-section'),
            res = Number(res);
        if (res > 1) {
            var current = res - 1;
        } else {
            var current = count;
        }
        action(current, datasection);
    })
    $(".collection-category .nav-item.active").parent().parent().addClass("active").parent().parent().addClass("active");
    initSearchBox();
    initTableOfContent();
    setProductInfoExpand();

    try {
        var pageRequestManager = Sys.WebForms.PageRequestManager.getInstance();
        pageRequestManager.add_endRequest(function () {
            initTableOfContent();
        });
    } catch (e) { }
    
    function action(current, datasection, view) {
        $('.' + datasection + ' .tab-titlexs').attr('data-tab', 'tab-' + current);
        var text = '',
            url = '',
            tab_id = '';
        $('.' + datasection + ' ul.tabs.tabs-title.hidden-xs li').each(function (e) {
            if ($(this).attr('data-tab') == 'tab-' + current) {
                var $this3 = $(this);
                title = $this3.find('span').text();
                url = $this3.attr('data-url');
                tab_id = $this3.attr('data-tab');
                if (!$this3.hasClass('has-content')) {
                    $this3.addClass('has-content');
                    getContentTab(url, "." + datasection + " ." + tab_id, view);
                }
            }
        })
        $("." + datasection + " .tab-titlexs span").text(title);
        $("." + datasection + " .tab-content").removeClass('current');
        $("." + datasection + " .tab-" + current).addClass('current');
    }
    function getContentTab(url, selector, view) {
        if (view == 'grid_4') {
            url = url + "?view=ajaxload4";
        } else {
            url = url + "?view=ajaxload";
        }
        var dataLgg = $(selector).parent().find('.tab-1 .owl-carousel').attr('data-lgg-items');
        var loadding = '<div class="loading"><div class="chasing-dots"><div></div><div></div><div></div></div></div>';
        $.ajax({
            type: 'GET',
            url: url,
            beforeSend: function () {
                $(selector).html(loadding);
            },
            success: function (data) {
                var content = $(data);
                $(selector).html(content.html());
                awe_lazyloadImage();
                ajaxCarousel(selector);
                $('.slick-home-new .add_to_cart').bind('click', addToCart);
                if (window.BPR)
                    return window.BPR.initDomEls(), window.BPR.loadBadges();
            },
            dataType: "html"
        });
    }
    function ajaxCarousel(selector) {
        $(selector + ' .slick-home-new').each(function () {
            $(this).slick({
                dots: false,
                infinite: false,
                speed: 300,
                slidesToShow: 4,
                slidesToScroll: 4,
                responsive: [
                    {
                        breakpoint: 1024,
                        settings: {
                            slidesToShow: 4,
                            slidesToScroll: 4
                        }
                    },
                    {
                        breakpoint: 991,
                        settings: {
                            slidesToShow: 3,
                            slidesToScroll: 3
                        }
                    },
                    {
                        breakpoint: 767,
                        settings: {
                            slidesToShow: 2,
                            slidesToScroll: 2,
                            dots: true
                        }
                    },
                    {
                        breakpoint: 480,
                        settings: {
                            slidesToShow: 2,
                            slidesToScroll: 2,
                            dots: true
                        }
                    }
                ]
            });
        })
    }
    function initSearchBox() {
        $(".search-box").keyEnter(function (e) {
            var action = $(e).find(".btn-search").attr("href");
            eval(action);
        });
        $(".search-box .input-search").attr("type", "search");
        $(".search-box .input-search").on("search", function () {
            if (!this.value) {
                var action = $(this).closest(".search-box").find(".btn-search").attr("href");
                eval(action);
            }
        });
    }
    function initTableOfContent() {
        var headerHeight = 0;
        $(".table-of-content-link").click(function (e) {
            var $this = $(this);
            e.preventDefault();

            //Thu gọn thanh mục lục
            $(".table-of-content .card-header .btn-toggle").click();
            setTimeout(function () {
                var target = $this.attr("href");
                $("html, body").animate({
                    scrollTop: $(target).offset().top - headerHeight
                }, 500);
            }, 500);

            //Click để xem tiếp nội dung nội dung
            if ($(".article-details").hasClass("limited"))
                $(".expand-more").click();

            return false;
        });
        if (window.location.hash) {
            var hash = window.location.hash;
            $("html, body").animate({
                scrollTop: $(hash).offset().top - headerHeight
            }, 3000, "swing");
        }
        $(".anchor-tag-name").css("visibility", "hidden");
        $(".table-of-content .card-header .btn-toggle").click(function (e) {
            e.preventDefault();
            var parent = $(this).closest(".table-of-content");
            parent.addClass("make-me-sticky");
            parent.find(".card-body").slideToggle();
        });
    }
    function setProductInfoExpand() {
        $(".expand-more").click(function (e) {
            e.preventDefault();
            var $this = $(this);
            var parent = $this.closest(".article-details");
            console.log(parent);
            if (parent.hasClass("limited")) {
                parent.removeClass("limited");
                $this.text("Thu gọn");

                var top = parent.closest(".article-details").offset().top + 150;
                $("html, body").animate({
                    scrollTop: top
                }, 1);
            } else {
                parent.addClass("limited");
                $this.text("Click để xem tiếp nội dung");
                var top = parent.closest(".article-details").offset().top;
                $("html, body").animate({
                    scrollTop: top
                }, 1000);
            }
        });
    }
});
// to get current year
function getYear() {
    var currentDate = new Date();
    var currentYear = currentDate.getFullYear();
    document.querySelector("#displayYear").innerHTML = currentYear;
}

getYear();


// isotope js
$(document).ready(function () {

    var $grid = $('.grid').isotope({
        itemSelector: '.all',
        layoutMode: 'fitRows'
    });
    var $grid = $('.grid').isotope({
        itemSelector: '.burger',
        layoutMode: 'fitRows'
    });
    var $grid = $('.grid').isotope({
        itemSelector: '.pizza',
        layoutMode: 'fitRows'
    });
    var $grid = $('.grid').isotope({
        itemSelector: '.all',
        layoutMode: 'fitRows'
    });
    var $grid = $('.grid').isotope({
        itemSelector: '.all',
        layoutMode: 'fitRows'
    });
    $('.filters_menu li').on('click', function () {
        $('.filters_menu li').removeClass('active');
        $(this).addClass('active');

        var filterValue = $(this).attr('data-filter');
        $grid.isotope({ filter: filterValue });
    });

});

let slideindex = 0;
const slides = document.querySelectorAll(".slide");
const dots = document.querySelectorAll(".dot");

function showSlide(n)
{
    slides.forEach(s => s.classList.remove("active"));
    dots.forEach(d => d.classList.remove("active"));

    slides[n].classList.add("active");
    dots[n].classList.add("active");

    index = n;
}

function changeSlide(n)
{
    showSlide(n);
}

setInterval(() =>
{
    index = (index + 1) % slides.length;
    showSlide(index);
}, 4000);
function openPreview(img)
{
    document.getElementById("previewImg").src = img.src;
    document.getElementById("previewBox").style.display = "flex";
}

function closePreview() {
    document.getElementById("previewBox").style.display = "none";
}


// nice select
$(document).ready(function() {
    $('select').niceSelect();
  });

/** google_map js **/
function myMap() {
    var mapProp = {
        center: new google.maps.LatLng(40.712775, -74.005973),
        zoom: 18,
    };
    var map = new google.maps.Map(document.getElementById("googleMap"), mapProp);
}

// client section owl carousel
$(".client_owl-carousel").owlCarousel({
    loop: true,
    margin: 0,
    dots: false,
    nav: true,
    navText: [],
    autoplay: true,
    autoplayHoverPause: true,
    navText: [
        '<i class="fa fa-angle-left" aria-hidden="true"></i>',
        '<i class="fa fa-angle-right" aria-hidden="true"></i>'
    ],
    responsive: {
        0: {
            items: 1
        },
        768: {
            items: 2
        },
        1000: {
            items: 2
        }
    }
});
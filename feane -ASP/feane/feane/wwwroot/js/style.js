let index = 0;
const slides = document.querySelectorAll(".slide");
const dots = document.querySelectorAll(".dot");

function showSlide(index) {
    if (!slides || slides.length === 0) return;
    if (!slides[index]) return;

    slides.forEach(s => s.classList.remove('active'));
    slides[index].classList.add('active');
}

function changeSlide(n) {
    showSlide(n);
}

setInterval(() => {
    index = (index + 1) % slides.length;
    showSlide(index);
}, 4000);
function openPreview(img) {
    document.getElementById("previewImg").src = img.src;
    document.getElementById("previewBox").style.display = "flex";
}

function closePreview() {
    document.getElementById("previewBox").style.display = "none";
}
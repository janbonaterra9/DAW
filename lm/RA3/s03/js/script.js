let boto = document.getElementById("canvia");
let text = document.getElementById("text");

boto.addEventListener("click", function () {
    text.textContent = "El text ha canviat!";
});

boto.addEventListener("click", function () {
  document.body.style.backgroundColor = "blue";
  boto.style.backgroundColor = "yellow";
})

let entrada = document.getElementById("escritura");
let resposta = document.getElementById("resposta")

entrada.addEventListener("input", function () {
    resposta.textContent = entrada.value;
});
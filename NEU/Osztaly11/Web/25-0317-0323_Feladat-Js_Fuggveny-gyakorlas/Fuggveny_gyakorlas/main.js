"use strict"

const app = document.getElementById("app")
app.classList.add("container", "mx-auto", "px-4", "py-8", "max-w-4xl")

function createHeader(title, subtitle) {
    const header = document.createElement("header")
    header.classList.add("text-center", "mb-10")
    const focim = document.createElement("h1")
    focim.textContent = title
    focim.classList.add("text-4xl", "font-bold", "text-indigo-700", "mb-3")
    const alcim = document.createElement("p")
    alcim.textContent = subtitle
    alcim.classList.add("text-xl", "text-gray-600")
    header.append(focim, alcim)
    return header
}

function createSection(title, description, bgColor = "bg-white") {
    const section = document.createElement("section")
    section.classList.add(`${bgColor}`, "p-6", "rounded-lg", "shadow-md", "mb-10")
    const szcim = document.createElement("h2")
    szcim.textContent = title
    szcim.classList.add("text-2xl", "font-semibold", "text-indigo-800", "mb-3")
    const szleiras = document.createElement("p")
    szleiras.textContent = description
    szleiras.classList.add("text-gray-700", "mb-6")
    section.append(szcim, szleiras)
    return section
}

function createButton(text, onClick, color = "indigo") {
    const button = document.createElement("button")
    button.textContent = text
    button.classList.add(`bg-${color}-500`, `hover:bg-${color}-600`, "text-white", "py-2", "px-4", "rounded-md", "transition", "duration-200")
    button.addEventListener("click", onClick)
    return button
}

const kepek = [
    {id: 1, image: "./img/elet_app.webp", caption: "Élet app"},
    {id: 2, image: "./img/ui_shop.webp", caption: "UI shop"},
    {id: 3, image: "./img/weboldal.png", caption: "Weboldal"}
];

const createCard = function(title, content, buttonText, buttonAction) {
    const card = document.createElement("div");
    card.className = "bg-white rounded-lg shadow-md p-6 mb-6";
    const h3 = document.createElement("h3");
    h3.textContent = title;
    h3.className = "text-xl font-semibold text-gray-800 mb-3";
    const contentDiv = document.createElement("div");
    contentDiv.className = "text-gray-700 mb-4";
    if (typeof content === "string") {
        contentDiv.textContent = content;
    } else {
        contentDiv.appendChild(content);
    }
    const button = createButton(buttonText, buttonAction);
    card.append(h3, contentDiv, button);
    return card;
};

const createGalleryItem = function(imageSrc, caption) {
    const galeria = document.createElement("div")
    galeria.classList.add("overflow-hidden", "rounded-lg", "shadow-md")
    const kepDiv = document.createElement("div")
    kepDiv.classList.add("w-full", "h-48", "bg-gray-300", "flex", "items-center", "justify-center")
    const kepSzoveg = document.createElement("span")
    kepSzoveg.textContent = "Kép: " + imageSrc
    kepSzoveg.classList.add("text-gray-600")
    kepDiv.appendChild(kepSzoveg)
    const captionDiv = document.createElement("div")
    captionDiv.textContent = caption
    captionDiv.classList.add("p-3", "text-center", "text-gray-700")
    galeria.append(kepDiv, captionDiv)
    return galeria;
};

let createList = function(items, ordered = false) {
    const list = ordered ? document.createElement("ol") : document.createElement("ul");
    list.classList.add(ordered ? "list-decimal" : "list-disc", "ml-6");
    items.forEach(item => {
        const li = document.createElement("li");
        li.textContent = item;
        li.className = "mb-2 text-gray-700";
        list.appendChild(li);
    });
    return list;
};

const navigation = (function() {
    const nav = document.createElement("nav");
    nav.className = "bg-indigo-800 text-white py-3 px-6 rounded-lg mb-8";
    const menuItems = ["Kezdőlap", "Szolgáltatások", "Galéria", "Kapcsolat"];
    const ul = document.createElement("ul");
    ul.className = "flex space-x-6 justify-center";
    menuItems.forEach(item => {
        const li = document.createElement("li");
        const a = document.createElement("a");
        a.textContent = item;
        a.href = "#" + item.toLowerCase();
        a.className = "hover:text-indigo-200 transition duration-200";
        li.appendChild(a);
        ul.appendChild(li);
    });
    nav.appendChild(ul);
    return nav;
})();

const quoteGenerator = (function() {
    const quotes = [
        {text: "Az élet olyan, mint a biciklizés. Hogy egyensúlyban maradj, mozgásban kell maradnod.", author: "Albert Einstein"},
        {text: "A siker nem végleges, a kudarc nem végzetes: a folytatás bátorsága az, ami számít.", author: "Winston Churchill"},
        {text: "A legnagyobb kockázat az, ha nem vállalunk kockázatot.", author: "Mark Zuckerberg"}
    ];
    const container = document.createElement("div");
    container.className = "bg-gray-100 p-5 rounded-lg italic mb-6";
    const quoteText = document.createElement("p");
    quoteText.className = "text-lg text-gray-800 mb-2";
    const quoteAuthor = document.createElement("p");
    quoteAuthor.className = "text-gray-600 text-right";
    let currentIndex = 0;
    function updateQuote() {
        const quote = quotes[currentIndex];
        quoteText.textContent = "„" + quote.text + "”";
        quoteAuthor.textContent = "-- " + quote.author;
        currentIndex++;
        if (currentIndex >= quotes.length) {
            currentIndex = 0;
        }
    }
    const button = createButton("Következő idézet", updateQuote, "blue");
    updateQuote();
    container.append(quoteText, quoteAuthor, button);
    return container;
})();

const counter = (function() {
    let count = 0;
    const container = document.createElement("div");
    container.className = "flex items-center justify-center space-x-4 bg-gray-50 p-4 rounded-lg";
    const display = document.createElement("span");
    display.textContent = count;
    display.className = "text-3xl font-bold text-indigo-700";
    const minus = createButton("-", () => { count--; display.textContent = count; }, "red");
    const reset = createButton("Reset", () => { count = 0; display.textContent = count; }, "gray");
    const plus = createButton("+", () => { count++; display.textContent = count; }, "green");
    container.append(minus, display, plus, reset);
    return container;
})();

const createColorCard = (color, name) => {
    const card = document.createElement("div");
    card.className = `w-full h-20 rounded-lg flex items-center justify-center mb-2 text-white font-bold ${color}`;
    card.textContent = name;

    card.addEventListener("mouseover", () => {
        card.classList.add("shadow-lg", "transform", "scale-105");
    });

    card.addEventListener("mouseout", () => {
        card.classList.remove("shadow-lg", "transform", "scale-105");
    });

    return card;
};

const createWeatherIcon = (type, description) => {
    const container = document.createElement("div");
    container.className = "flex flex-col items-center justify-center p-4";

    const iconDiv = document.createElement("div");
    iconDiv.className = "text-4xl mb-2";

    switch (type) {
        case "sun":
            iconDiv.textContent = "☀️"; break;
        case "cloud":
            iconDiv.textContent = "☁️"; break;
        case "rain":
            iconDiv.textContent = "🌧️"; break;
        case "snow":
            iconDiv.textContent = "❄️"; break;
        default:
            iconDiv.textContent = "🌈";
    }

    const descSpan = document.createElement("span");
    descSpan.textContent = description;
    descSpan.className = "text-gray-700";

    container.append(iconDiv, descSpan);
    return container;
};

const createStatBar = (label, percentage) => {
    const container = document.createElement("div");
    container.className = "mb-4";

    const labelDiv = document.createElement("div");
    labelDiv.className = "flex justify-between mb-1";

    const nameSpan = document.createElement("span");
    nameSpan.textContent = label;
    nameSpan.className = "text-gray-700";

    const percentSpan = document.createElement("span");
    percentSpan.textContent = `${percentage}%`;
    percentSpan.className = "text-gray-700";

    labelDiv.append(nameSpan, percentSpan);

    const barContainer = document.createElement("div");
    barContainer.className = "w-full bg-gray-200 rounded-full h-2.5";

    const bar = document.createElement("div");
    bar.className = "bg-indigo-600 h-2.5 rounded-full";
    bar.style.width = `${percentage}%`;

    barContainer.appendChild(bar);
    container.append(labelDiv, barContainer);
    return container;
};

document.addEventListener("DOMContentLoaded", () => {
    app.appendChild(createHeader("JavaScript Függvény Típusok", "A különböző típusú függvények bemutatása"));
    app.appendChild(navigation);

    const foSzekcio = createSection("Bemutatkozás", "Üdvözöljük az oldalunkon! Ezen az oldalon különböző JavaScript függvény típusokkal ismerkedhet meg.", "bg-indigo-50");
    foSzekcio.appendChild(quoteGenerator);
    foSzekcio.appendChild(createCard("Hello CsPS!", "Ez a kártya function expression-nel készült.", "Kattints rám!", () => alert("Szép munka!")));
    foSzekcio.appendChild(counter);
    app.appendChild(foSzekcio);

    const szolgaltatasok = createSection("Szolgáltatások", "Amit kínálunk:");
    szolgaltatasok.appendChild(createList(["Weboldal készítés", "UI tervezés", "Mobil alkalmazás fejlesztés", "Tanácsadás"]));
    app.appendChild(szolgaltatasok);

    const statisztikak = createSection("Statisztikák", "Tudásszintjeink:");
    statisztikak.appendChild(createStatBar("JavaScript", 90));
    statisztikak.appendChild(createStatBar("Tailwind CSS", 75));
    statisztikak.appendChild(createStatBar("HTML", 95));
    app.appendChild(statisztikak);

    const idojaras = createSection("Időjárás", "A heti előrejelzés:");
    const idojarasKontener = document.createElement("div");
    idojarasKontener.className = "grid grid-cols-2 sm:grid-cols-5 gap-4";
    idojarasKontener.append(
        createWeatherIcon("sun", "Napos idő"),
        createWeatherIcon("cloud", "Felhős idő"),
        createWeatherIcon("rain", "Esős idő"),
        createWeatherIcon("snow", "Havazás"),
        createWeatherIcon("rainbow", "Szivárvány")
    );
    idojaras.appendChild(idojarasKontener);
    app.appendChild(idojaras);

    const szinesKartyak = createSection("Színes kártyák", "Vidd az egeret egy kártya fölé!");
    szinesKartyak.appendChild(createColorCard("bg-red-500", "Veszély"));
    szinesKartyak.appendChild(createColorCard("bg-green-600", "Biztonság"));
    szinesKartyak.appendChild(createColorCard("bg-blue-500", "Információ"));
    szinesKartyak.appendChild(createColorCard("bg-yellow-500", "Figyelmeztetés"));
    app.appendChild(szinesKartyak);

    const galeriaSzekcio = createSection("Galéria", "Néhány munkánk:");
    const galeriaKontener = document.createElement("div");
    galeriaKontener.className = "grid grid-cols-1 sm:grid-cols-3 gap-4";
    kepek.forEach(kep => galeriaKontener.appendChild(createGalleryItem(kep.image, kep.caption)));
    galeriaSzekcio.appendChild(galeriaKontener);
    app.appendChild(galeriaSzekcio);

    const footer = document.createElement("footer");
    footer.className = "text-center text-gray-500 py-6";
    footer.textContent = "© 2025 CsPS - JavaScript függvény gyakorlás";
    app.appendChild(footer);
});

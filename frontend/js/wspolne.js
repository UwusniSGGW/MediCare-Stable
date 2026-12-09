// Wspolny szkielet: renderuje nawigacje na kazdej stronie.
// Kazda podstrona ma <nav id="nawigacja"></nav> i dolacza ten plik.

const LINKI = [
    ['index.html', 'Strona główna'],
    ['strony/logowanie.html', 'Logowanie'],
    ['strony/rejestracja.html', 'Rejestracja'],
    ['strony/reset-hasla.html', 'Reset hasła'],
    ['strony/panel.html', 'Panel użytkownika'],
    ['strony/skierowanie.html', 'Skierowanie'],
    ['strony/wyszukiwanie.html', 'Wyszukiwanie terminów'],
    ['strony/terminy.html', 'Terminy'],
];

function initNawigacja() {
    const nav = document.getElementById('nawigacja');
    if (!nav) return;

    // Strony w katalogu strony/ maja inne sciezki wzgledne niz index.html.
    const wPodkatalogu = window.location.pathname.includes('/strony/');
    const prefix = wPodkatalogu ? '../' : '';

    for (const [cel, tekst] of LINKI) {
        const a = document.createElement('a');
        a.href = prefix + cel;
        a.textContent = tekst;
        nav.appendChild(a);
    }
}

document.addEventListener('DOMContentLoaded', initNawigacja);

// TODO: obsluga auth key / ciasteczka po podpieciu backendu (logowanie -> int jako ciasteczko).

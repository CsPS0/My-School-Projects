<?php
$menuItems = [
    ['text' => 'Rács nézet', 'url' => 'index.php?view=grid', 'view' => 'grid'],
    ['text' => 'Táblázatos nézet', 'url' => 'index.php?view=table', 'view' => 'table'],
];
$aktivOsztalyok = 'inline-block text-slate-100 no-underline px-4 py-2 rounded-md bg-slate-800 border border-slate-700 hover:bg-blue-600 transition-colors duration-300 whitespace-nowrap';
$inaktivOsztalyok = 'inline-block text-slate-100 no-underline px-4 py-2 rounded-md border border-transparent hover:bg-blue-600 transition-colors duration-300 whitespace-nowrap';
?>
<nav class="bg-slate-950 px-8 py-4 flex flex-wrap justify-between items-center border-b-2 border-slate-700 gap-4">
    <div class="flex items-center gap-4">
        <img src="./images/nasa_logo.png" alt="NASA Logo" class="h-11 w-auto object-contain" onerror="this.style.display='none'">
        <h1 class="m-0 text-2xl font-bold tracking-wide">Űrprogramok</h1>
    </div>

    <ul class="flex flex-wrap justify-center sm:justify-end gap-3 m-0 p-0 list-none w-full sm:w-auto mt-2 sm:mt-0">
        <?php foreach ($menuItems as $item): ?>
            <li>
                <a href="<?= $item['url'] ?>" class="<?= $item['view'] === $view ? $aktivOsztalyok : $inaktivOsztalyok ?>"><?= $item['text'] ?></a>
            </li>
        <?php endforeach; ?>
    </ul>
</nav>

<h1 class="my-4 text-center text-4xl font-bold text-cyan-600"><?= $title ?></h1>

<?php
$fejlecek = [
    "Gyártó" => "text-left",
    "Megnevezés" => "text-left",
    "Átmérő" => "text-center",
    "Felbontás" => "text-center",
    "Technológia" => "text-center",
    "Ár" => "text-right",
];
?>
<div class="overflow-x-auto rounded-xl border border-cyan-200 shadow-sm">
    <table class="min-w-full overflow-hidden rounded-xl">
        <thead class="bg-cyan-600 text-white">
            <tr>
                <?php foreach ($fejlecek as $fejlec => $igazitas): ?>
                    <th class="px-4 py-3 text-sm font-semibold <?= $igazitas ?>"><?= $fejlec ?></th>
                <?php endforeach; ?>
            </tr>
        </thead>
        <tbody class="divide-y divide-cyan-100">
            <?php foreach ($televisions as $tv): ?>
                <tr class="odd:bg-white even:bg-cyan-50 hover:bg-cyan-100 transition">
                    <td class="px-4 py-2 text-left"><?= $tv->manufacturer_name ?></td>
                    <td class="px-4 py-2 text-left"><?= $tv->name ?></td>
                    <td class="px-4 py-2 text-center"><?= $tv->size ?>"</td>
                    <td class="px-4 py-2 text-center"><?= $tv->resolution ?></td>
                    <td class="px-4 py-2 text-center"><?= $tv->technology ?></td>
                    <td class="px-4 py-2 text-right font-bold text-cyan-700">
                        <?= number_format($tv->price, 0, ',', '&nbsp;') ?>&nbsp;Ft
                    </td>
                </tr>
            <?php endforeach; ?>
        </tbody>
    </table>
</div>

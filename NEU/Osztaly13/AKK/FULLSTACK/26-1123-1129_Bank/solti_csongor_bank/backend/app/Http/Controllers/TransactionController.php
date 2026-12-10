<?php

namespace App\Http\Controllers;

use App\Http\Requests\TransactionRequest;
use App\Http\Resources\TransactionResource;
use App\Models\Account;
use App\Models\Transaction;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;

class TransactionController extends Controller
{
    private const RELATIONS = ['senderAccount.client', 'recipientAccount.client'];

    public function index()
    {
        return TransactionResource::collection(Transaction::with(self::RELATIONS)->get());
    }

    public function store(TransactionRequest $request)
    {
        $data = $request->validated();

        // v. everything in one DB transaction: if anything throws, nothing is saved
        $transaction = DB::transaction(function () use ($data) {
            // vi. lock both rows so parallel transfers can't spend the same balance twice
            $sender = Account::lockForUpdate()->findOrFail($data['sender_account_id']);
            $recipient = Account::lockForUpdate()->findOrFail($data['recipient_account_id']);

            // ii.-iii. not enough money: 422 in the normal validation error format
            if ($sender->balance < $data['amount']) {
                throw ValidationException::withMessages([
                    'amount' => 'A küldő bankszámla egyenlege nem elegendő a tranzakcióhoz!',
                ]);
            }

            // iv. move the money
            $sender->decrement('balance', $data['amount']);
            $recipient->increment('balance', $data['amount']);

            // i. the time is set here, not taken from the request
            return Transaction::create([...$data, 'transaction_at' => now()]);
        });

        // vii.
        return new TransactionResource($transaction->load(self::RELATIONS));
    }

    public function show(Transaction $transaction)
    {
        return new TransactionResource($transaction->load(self::RELATIONS));
    }
}

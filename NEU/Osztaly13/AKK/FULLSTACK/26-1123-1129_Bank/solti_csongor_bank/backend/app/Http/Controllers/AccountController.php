<?php

namespace App\Http\Controllers;

use App\Http\Requests\AccountRequest;
use App\Http\Resources\AccountResource;
use App\Models\Account;
use Illuminate\Database\QueryException;

class AccountController extends Controller
{
    // owner + sent transactions with their recipient (and its owner) + received transactions with their sender (and its owner)
    private const RELATIONS = [
        'client',
        'sentTransactions.recipientAccount.client',
        'receivedTransactions.senderAccount.client',
    ];

    public function index()
    {
        return AccountResource::collection(Account::with(self::RELATIONS)->get());
    }

    public function store(AccountRequest $request)
    {
        $account = Account::create($request->validated());

        return new AccountResource($account->load(self::RELATIONS));
    }

    public function show(Account $account)
    {
        return new AccountResource($account->load(self::RELATIONS));
    }

    public function update(AccountRequest $request, Account $account)
    {
        $account->update($request->validated());

        return new AccountResource($account->load(self::RELATIONS));
    }

    public function destroy(Account $account)
    {
        try {
            $account->delete();
        } catch (QueryException $e) {
            // an account that has transactions can't be deleted (foreign key)
            return response()->json(['message' => 'Nem sikerült törölni a bankszámlát, mert tartoznak hozzá tranzakciók!'], 500);
        }

        return response()->noContent();
    }
}

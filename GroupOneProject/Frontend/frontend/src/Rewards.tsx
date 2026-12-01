import { useState } from 'react'
import { Boxes, Gift, Package, Plus, Trash2 } from 'lucide-react'
import { api } from './api'
import { field } from './format'
import { Empty, FormDialog } from './ui'
import type { Account, Reward, RunAction } from './types'

type Dialog = { kind: 'new' } | { kind: 'claim' | 'stock' | 'remove'; reward: Reward }

export default function Rewards({ rewards, account, points, run, busy }: {
  rewards: Reward[]; account: Account; points: number; run: RunAction; busy: boolean
}) {
  const [dialog, setDialog] = useState<Dialog | null>(null)
  const close = () => setDialog(null)
  const student = account.role === 'Student'
  return <section className="panel"><div className="panel-heading">
    <h2><Gift size={20} />Reward catalog</h2>
    {student && <span className="points">{points.toLocaleString()} pts available</span>}
    {account.isOrganizationAdmin && <button className="button primary small" onClick={() => setDialog({ kind: 'new' })}><Plus size={16} /> Add reward</button>}
  </div>
    {rewards.length === 0
      ? <Empty icon={Gift} title="No rewards in the catalog yet">{account.isOrganizationAdmin ? 'Add a reward and its starting stock.' : 'Campus rewards will appear here when they are available.'}</Empty>
      : <div className="reward-grid">{rewards.map(reward => <article className="reward-card" key={reward.rewardId}>
        <div className="item-heading"><span className="big-icon gold-tint"><Gift size={24} /></span><span className="points">{reward.cost} pts</span></div>
        <h3>{reward.name}</h3><p className="meta"><span><Package size={15} />{reward.quantity === 0 ? 'Out of stock' : reward.quantity + ' in stock'}</span></p>
        {student && <button className="button primary small" disabled={busy || reward.quantity <= 0 || points < reward.cost}
          onClick={() => setDialog({ kind: 'claim', reward })}>{reward.quantity <= 0 ? 'Out of stock' : points < reward.cost
            ? (reward.cost - points) + ' more points needed' : 'Claim reward'}</button>}
        {account.isOrganizationAdmin && <div className="row-actions">
          <button className="button subtle small" onClick={() => setDialog({ kind: 'stock', reward })}><Boxes size={15} /> Adjust stock</button>
          <button className="icon-button destructive" aria-label={'Remove ' + reward.name} title="Remove reward"
            onClick={() => setDialog({ kind: 'remove', reward })}><Trash2 size={16} /></button></div>}
      </article>)}</div>}
    {dialog?.kind === 'new' && <FormDialog title="Add reward" submitLabel="Add reward" close={close}
      submit={fields => run(() => api('/rewards', 'POST', { name: field(fields, 'name'), cost: Number(field(fields, 'cost')),
        quantity: Number(field(fields, 'quantity')) }), 'Reward added to the catalog.')}>
      <label>Reward name<input name="name" required autoFocus /></label><div className="form-grid">
        <label>Cost in points<input name="cost" type="number" min="1" max="2147483647" required /></label>
        <label>Starting stock<input name="quantity" type="number" min="1" max="2147483647" required /></label></div>
    </FormDialog>}
    {dialog?.kind === 'stock' && <FormDialog title="Adjust reward stock" submitLabel="Update stock" close={close}
      submit={fields => run(() => api('/rewards/' + dialog.reward.rewardId + '/stock', 'POST', {
        change: Number(field(fields, 'amount')) * Number(field(fields, 'direction')),
      }), 'Stock updated.')}>
      <p><strong>{dialog.reward.name}</strong> · {dialog.reward.quantity} in stock</p>
      <div className="form-grid"><div><label htmlFor="stock-direction">Adjustment</label><select id="stock-direction" name="direction"><option value="1">Add stock</option>
        <option value="-1">Remove stock</option></select></div>
        <label>Quantity<input name="amount" type="number" min="1" max="2147483647" required /></label></div>
    </FormDialog>}
    {dialog?.kind === 'claim' && <FormDialog title="Claim reward" submitLabel="Confirm claim" close={close}
      submit={() => run(() => api('/rewards/' + dialog.reward.rewardId + '/claims', 'POST'), 'Reward claimed. Check your email for confirmation.')}>
      <p>Spend <strong>{dialog.reward.cost} points</strong> on <strong>{dialog.reward.name}</strong>?</p>
      <p>A confirmation email will go to {account.email}.</p>
    </FormDialog>}
    {dialog?.kind === 'remove' && <FormDialog title="Remove reward" submitLabel="Remove reward" close={close} danger
      submit={() => run(() => api('/rewards/' + dialog.reward.rewardId, 'DELETE'), 'Reward removed.')}>
      <p>Remove <strong>{dialog.reward.name}</strong> from the campus catalog?</p>
    </FormDialog>}
  </section>
}
